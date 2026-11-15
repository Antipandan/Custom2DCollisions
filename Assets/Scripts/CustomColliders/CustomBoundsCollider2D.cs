using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CustomUtility;
using DefaultNamespace;
using UnityEngine;
    public abstract class CustomBoundsCollider2D : MonoBehaviour
    {
        [SerializeField] protected SpriteMover spriteMover;
        [SerializeField] protected IntersectionCollisionStrategy intersectionStrategy;
        [SerializeField] protected bool drawAABBOutline = false;
        protected static readonly List<CustomBoundsCollider2D> instantiatedColliders = new List<CustomBoundsCollider2D>();
        protected static readonly List<CollisionPairs> allCollisionPairs = new List<CollisionPairs>();
        protected static readonly HashSet<CollisionPairs> intersectionCollidersLUT = new HashSet<CollisionPairs>();
        protected static readonly List<CollisionPairs> intersectingColliders = new List<CollisionPairs>();
        protected const float kEpsilon = 0.0001f;
        protected static BoundsCollider boundsCollider;
        protected Vector2[] faceNormals = new []{Vector2.up};
        protected Vector2[] rotatedFaceNormals;
        protected Bounds aabb;
        
        public static BoundsCollider BoundsCollider
        {
            get => boundsCollider;
            set => boundsCollider = value;
        }

        public Bounds AABB
        {
            get => aabb;
            set => aabb = value;
        }

        public Vector2[] FaceNormals
        {
            get => faceNormals;
        }

        public SpriteMover SpriteMover
        {
            get => spriteMover;
        }

        public Vector2 MovementDirection
        {
            get => spriteMover.MovementDirection;
            set => spriteMover.MovementDirection = value;
        }

        public Vector2[] RotatedFaceNormals
        {
            get => rotatedFaceNormals;
        }

        protected virtual void Awake()
        {
            CheckReferences();
            AddNewCustomBoundsCollider(this);
            rotatedFaceNormals = faceNormals;
            UpdateFaceNormals();
        }

        protected virtual void FixedUpdate()
        {
            CheckCollisionBounds();
            UpdateFaceNormals();
            CheckCollisionObjects();
        }

        protected void OnDrawGizmos()
        {
            // we cant use aabb here because it loads in awake which isn't initalized in editor edit mode
            if (drawAABBOutline) spriteMover.SpriteBounds.DrawAABBOutlineGizmo2D();
        }

        protected virtual void OnDestroy()
        {
            instantiatedColliders.Remove(this);
        }

        protected virtual void CheckReferences()
        {
            // short cut making this property static
            if (boundsCollider == null) boundsCollider = FindAnyObjectByType<BoundsCollider>();
            if (boundsCollider == null) Logging.LogRegularStringMessage($"{nameof(boundsCollider)} not found", ErrorSeverity.Warning);
            ReferenceValidator.CheckComponentForNull(ref spriteMover, gameObject, nameof(spriteMover));
            if (spriteMover != null)
            {
                aabb = spriteMover.SpriteBounds;
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void AddNewCustomBoundsCollider(CustomBoundsCollider2D newCollider)
        {
            instantiatedColliders.Add(newCollider);
        }

        protected virtual void CheckCollisionObjects()
        {
            if (intersectionStrategy == null || instantiatedColliders.Count <= 0) return;
            CollisionPairs[] allCollisionPairs = FindAllCollisionPairs(instantiatedColliders);
            Debug.Log($"all collision pairs: {allCollisionPairs.Length}");
            CollisionPairs[] filteredCollisionPairs = FilterCollisionPairs(allCollisionPairs);
            // this could probably be inlined but this is easier to read for me personally
            intersectionStrategy?.DetectCollisionNarrow(filteredCollisionPairs);
        }

        private CollisionPairs[] FilterCollisionPairs(CollisionPairs[] collisionPairs)
        {
            List<CollisionPairs> collisionPairsList = new List<CollisionPairs>();
            for (int i = 0; i < collisionPairs.Length; i++)
            {
                CollisionPairs pair = collisionPairs[i];
                if (intersectionStrategy.CheckCollisionBroad(pair)) collisionPairsList.Add(pair);
            }
            return collisionPairsList.ToArray();
        }

        private CollisionPairs[] FindAllCollisionPairs(List<CustomBoundsCollider2D> colliders)
        {
            int length = colliders.Count;
            // -2 for pair since there are two of them see combinatorics
            int facLength = factorial(length);
            int facDenominatorLength = factorial(length - 2);
            int facSomething = factorial(2);
            
            int nrUniqueColliders = facLength / (facDenominatorLength * facSomething);
            CollisionPairs[] collisionPairs = new CollisionPairs[nrUniqueColliders];
            for (int i = 0; i < colliders.Count; i++)
            {
                bool hasAdded = false;
                for (int j = i + 1; j < colliders.Count; j++)
                {
                    CustomBoundsCollider2D collider1 = colliders[i];
                    CustomBoundsCollider2D collider2 = colliders[j];
                    if (collider1 == collider2) continue;
                    CollisionPairs pair = new CollisionPairs(collider1, collider2);
                    if (hasAdded || collisionPairs.Contains(pair)) continue;
                    hasAdded = true;
                    collisionPairs[i] = pair;
                }
            }

            return collisionPairs;

            static int factorial(int n)
            {
                int result = 1;
                for (int i = n; i >= 1; i--)
                {
                    result *= i;
                }

                return result;
            }
        }

        private static void AddNewCollisionPair(CollisionPairs pair)
        {
            intersectionCollidersLUT.Add(pair);
            intersectingColliders.Add(pair);
        }

        private static void RemoveCollisionPair(CollisionPairs pair)
        {
            intersectionCollidersLUT.Remove(pair);
            intersectingColliders.Remove(pair);
        }

        public void FlipXMovement()
        {
            Vector2 oldDirection = spriteMover.MovementDirection;
            spriteMover.MovementDirection = new Vector2(oldDirection.x * -1, oldDirection.y);
        }

        public void FlipYMovement()
        {
            Vector2 oldDirection = spriteMover.MovementDirection;
            spriteMover.MovementDirection = new Vector2(oldDirection.x, oldDirection.y * -1);
        }
        
        protected abstract void CheckCollisionBounds();

        /// <summary>
        /// Returns the min and max values that are projected onto a seperating axis.
        /// Values will be sorted from minimum to maximum. Number of values depends on
        /// the shape being checked for collision. Get minimum by indexing the first value
        /// and the biggest by indexing into lenght of array - 1
        /// </summary>
        /// <param name="seperatingAxis">Seperating axis where points will be projected onto</param>
        public abstract float[] ProjectPointsOntoSeperatingAxis(Vector2 seperatingAxis);

        private void UpdateFaceNormals()
        {
            if (faceNormals == null || faceNormals.Length <= 0) return;
            for (int i = 0; i < faceNormals.Length; i++)
            {
                rotatedFaceNormals[i] = faceNormals[i] * Matrix2x2.ConstructRotationMatrixDegrees(gameObject.transform.rotation.eulerAngles.z);
            }
        }
    }