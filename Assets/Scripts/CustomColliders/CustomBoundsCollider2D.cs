using System;
using System.Collections.Generic;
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
        protected static readonly List<CollisionPairs> intersectingColliders = new List<CollisionPairs>();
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
        }

        protected virtual void FixedUpdate()
        {
            CheckCollisionBounds();
            UpdateFaceNormals();
            if (intersectingColliders.Count <= 0) return;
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
            if (intersectionStrategy == null) return;
            for (int i = 0; i < instantiatedColliders.Count; i++)
            {
                CustomBoundsCollider2D boundsCollider2D = instantiatedColliders[i];
                CollisionPairs foundCollisionPairs = new CollisionPairs(this, boundsCollider2D);

                if (intersectionStrategy.CheckCollisionBroad(foundCollisionPairs)) continue;
                if (!intersectingColliders.Contains(foundCollisionPairs)) intersectingColliders.Add(foundCollisionPairs);
                else intersectingColliders.Remove(foundCollisionPairs);
            }
            intersectionStrategy?.DetectCollisionNarrow(intersectingColliders.ToArray());
        }

        protected virtual bool CheckCollisionBroad(CustomBoundsCollider2D otherCollider)
        {
            return otherCollider != this && otherCollider.spriteMover.SpriteRenderer.bounds.Intersects(spriteMover.SpriteRenderer.bounds);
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