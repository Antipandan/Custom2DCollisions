using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CustomUtility;
using UnityEngine;

namespace DefaultNamespace
{
    public abstract class CustomBoundsCollider2D : MonoBehaviour
    {
        [SerializeField] protected SpriteMover spriteMover;
        protected static readonly List<CustomBoundsCollider2D> instantiatedColliders = new List<CustomBoundsCollider2D>();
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
            CheckCollisionObjects();
        }
        
        protected virtual void OnDestroy()
        {
            instantiatedColliders.Remove(this);
        }

        protected virtual void CheckReferences()
        {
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

        protected virtual void CheckCollisionBounds()
        {
            return;
        }

        protected abstract void CheckCollisionObjects();

        protected abstract void GetMaxAABB();
        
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

    }
}