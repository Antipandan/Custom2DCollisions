using CustomUtility;
using UnityEngine;

namespace DefaultNamespace
{
    public sealed class CustomBoundsCollider2DCircle : CustomBoundsCollider2D
    {
        private float radius = 0f;
        protected override void Awake()
        {
            base.Awake();
            radius = (aabb.max.x - aabb.min.x) / 2f;
        }

        protected override void CheckCollisionObjects()
        {
            return;
        }

        protected override void CheckCollisionBounds()
        {
            // spaghetti but computer like I think!
            Vector2 minPosition = boundsCollider.GetMinPosition;
            Vector2 maxPosition = boundsCollider.GetMaxPosition;
            if (gameObject.transform.position.x + radius >= maxPosition.x)
            {
                FlipXMovement();
            }
            else if (gameObject.transform.position.x - radius <= minPosition.x)
            {
                FlipXMovement();
            }

            if (gameObject.transform.position.y + radius >= maxPosition.y)
            {
                FlipYMovement();
            }
            
            else if (gameObject.transform.position.y - radius <= minPosition.y)
            {
                FlipYMovement();
            }
        }

        protected override void GetMaxAABB()
        {
            
        }
    }
}