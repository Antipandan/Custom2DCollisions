using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CustomUtility;
using UnityEngine;

namespace DefaultNamespace
{
    public abstract class CustomBoundsCollider2D : MonoBehaviour
    {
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
            ReferenceValidator.CheckComponentForNull(ref boundsCollider, gameObject, nameof(boundsCollider));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void AddNewCustomBoundsCollider(CustomBoundsCollider2D newCollider)
        {
            instantiatedColliders.Add(newCollider);
        }

        protected abstract void CheckCollisionBounds();

        protected abstract void CheckCollisionObjects();


    }
}