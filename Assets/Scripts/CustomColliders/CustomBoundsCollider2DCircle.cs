using System;
using System.Collections.Generic;
using CustomUtility;
using UnityEngine;

namespace DefaultNamespace
{
    public sealed class CustomBoundsCollider2DCircle : CustomBoundsCollider2D
    {
        private float radius = 0f;

        public float Radius
        {
            get => radius;
        }

        protected override void Awake()
        {
            base.Awake();
            radius = (aabb.max.x - aabb.min.x) / 2f;
            faceNormals = new[] { Vector2.up };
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
        
        public override float[] ProjectPointsOntoSeperatingAxis(Vector2 seperatingAxis)
        {
            Vector2 middle = transform.position;
            float projectedValue = Vector2.Dot(middle, seperatingAxis);
            float projectedValueRadiusPositive = projectedValue + radius;
            float projectedValueRadiusNegative = projectedValue - radius;
            float[] values = { projectedValueRadiusNegative, projectedValueRadiusPositive };
            Array.Sort(values);
            return new []{projectedValueRadiusPositive, projectedValueRadiusNegative};
        }
    }
}