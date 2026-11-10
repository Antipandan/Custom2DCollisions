using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CustomUtility;
using DefaultNamespace;
using UnityEngine;
    public abstract class CustomBoundsCollider2D : MonoBehaviour
    {
        [SerializeField] protected SpriteMover spriteMover;
        [SerializeField] protected bool drawAABBOutline = false;
        [SerializeField] protected IntersectionCollisionStrategy intersectionStrategy;
        protected static readonly List<CustomBoundsCollider2D> instantiatedColliders = new List<CustomBoundsCollider2D>();
        protected static readonly List<CollisionPairs> intersectingColliders = new List<CollisionPairs>();
        protected static BoundsCollider boundsCollider;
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

        protected virtual void Awake()
        {
            CheckReferences();
            AddNewCustomBoundsCollider(this);
        }

        protected virtual void FixedUpdate()
        {
            CheckCollisionBounds();
            List<CustomBoundsCollider2D> foundColliders = new List<CustomBoundsCollider2D>(2);
            if (instantiatedColliders.Count < 2) return;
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
            for (int i = 0; i < instantiatedColliders.Count; i++)
            {
                CustomBoundsCollider2D boundsCollider2D = instantiatedColliders[i];
                // detta känns fel men måste få det att fungera så...
                CollisionPairs newCollisionPair = new CollisionPairs(this, boundsCollider2D);

                if (CheckCollisionBroad(boundsCollider2D))
                {
                    Debug.Log($"is intersecting");
                    if (!intersectingColliders.Contains(newCollisionPair)) intersectingColliders.Add(newCollisionPair);
                }
                else
                {
                    intersectingColliders.Remove(newCollisionPair);
                }
            }
            intersectionStrategy?.DetectCollisions(intersectingColliders.ToArray());
        }

        public virtual bool CheckCollisionBroad(CustomBoundsCollider2D otherCollider)
        {
            return otherCollider != this && otherCollider.spriteMover.SpriteRenderer.bounds.Intersects(spriteMover.SpriteRenderer.bounds);
        }

        protected void FlipXMovement()
        {
            Vector2 oldDirection = spriteMover.MovementDirection;
            spriteMover.MovementDirection = new Vector2(oldDirection.x * -1, oldDirection.y);
        }

        protected void FlipYMovement()
        {
            Vector2 oldDirection = spriteMover.MovementDirection;
            spriteMover.MovementDirection = new Vector2(oldDirection.x, oldDirection.y * -1);
        }
        
        protected abstract void CheckCollisionBounds();

        public abstract Vector2[] ShapeNormals();

    }