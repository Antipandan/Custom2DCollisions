using CustomUtility;
using UnityEngine;

namespace DefaultNamespace
{
    public sealed class CustomBoundsCollider2DCircle : CustomBoundsCollider2D
    {
        [SerializeField] private SpriteMover spriteMover;
        private float radius = 0f;
        protected override void Awake()
        {
            base.Awake();
            radius = (aabb.max.x - aabb.min.x) / 2f;
        }

        protected override void CheckReferences()
        {
            // quick way of finding it
            if (BoundsCollider == null) boundsCollider = FindAnyObjectByType<BoundsCollider>();
            if (boundsCollider == null) Logging.LogRegularStringMessage($"{nameof(boundsCollider)} not found)", ErrorSeverity.Error);
            ReferenceValidator.CheckComponentForNull(ref spriteMover, gameObject, nameof(spriteMover));
            if (spriteMover != null)
            {
                aabb = spriteMover.SpriteBounds;
            }
        }

        protected override void CheckCollisionObjects()
        {
            return;
        }

        protected override void CheckCollisionBounds()
        {
            Vector2 minPosition = boundsCollider.GetMinPosition;
            Vector2 maxPosition = boundsCollider.GetMaxPosition;
            if (gameObject.transform.position.x + radius >= maxPosition.x)
            {
                Debug.Log($"right");
            }
            else if (gameObject.transform.position.x - radius <= minPosition.x)
            {
                Debug.Log($"left");
            }

            if (gameObject.transform.position.y + radius >= maxPosition.y)
            {
                Debug.Log($"top");
            }
            
            else if (gameObject.transform.position.y - radius <= minPosition.y)
            {
                Debug.Log($"bottom");
            }
        }
    }
}