using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CustomUtility;
using UnityEngine;
    public abstract class CustomBoundsCollider2D : MonoBehaviour
    {
        [SerializeField] protected SpriteMover spriteMover;
        [SerializeField] protected bool drawAABBOutline = false;
        protected const float kEpsilon = 0.0001f;
        protected static BoundsCollider boundsCollider;
        protected Vector2[] faceNormals = new []{Vector2.up};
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
        
        public Vector2[] RotatedFaceNormals
        {
            get => UpdateFaceNormals();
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
        

        protected virtual void Awake()
        {
            CheckReferences();
            UpdateFaceNormals();
        }
        

        protected virtual void Update()
        {
            CheckCollisionBounds();
            UpdateFaceNormals();
        }

        protected void OnDrawGizmos()
        {
            // we cant use aabb here because it loads in awake which isn't initalized in editor edit mode
            if (drawAABBOutline) spriteMover.SpriteBounds.DrawAABBOutlineGizmo2D();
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

        private Vector2[] UpdateFaceNormals()
        {
            Vector2[] result = new Vector2[faceNormals.Length];
            if (faceNormals == null || faceNormals.Length <= 0) return null;
            for (int i = 0; i < faceNormals.Length; i++)
            {
                result[i] = faceNormals[i] * Matrix2x2.ConstructRotationMatrixDegrees(gameObject.transform.rotation.eulerAngles.z);
            }
            return result;
        }
        
        public virtual void Randomize(System.Random rand)
        {
            if (rand == null) return;
            this.drawAABBOutline = false;
            Vector2 oldMovementDirection = this.MovementDirection;
            this.MovementDirection = oldMovementDirection.RandomizeVector(Vector2.one, Vector2.one * 10f);
            this.spriteMover.magnitude = rand.RangeFloat(1f, 30f);
        }

    }