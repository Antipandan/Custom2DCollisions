using System;
using System.Collections.Generic;
using CustomUtility;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;
using Random = Unity.Mathematics.Random;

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
                float difference = maxPosition.x - radius - kEpsilon;
                FlipXMovement();
                gameObject.transform.position = new Vector2(difference, gameObject.transform.position.y);
            }
            
            else if (gameObject.transform.position.x - radius <= minPosition.x)
            {
                float difference = minPosition.x + radius + kEpsilon;
                FlipXMovement();
                gameObject.transform.position = new Vector2(difference, gameObject.transform.position.y);
            }

            if (gameObject.transform.position.y + radius >= maxPosition.y)
            {
                float difference = maxPosition.y - radius - kEpsilon;
                FlipYMovement();
                gameObject.transform.position = new Vector2(gameObject.transform.position.x, difference);
            }
            
            else if (gameObject.transform.position.y - radius <= minPosition.y)
            {
                float difference = minPosition.y + radius + kEpsilon;
                FlipYMovement();
                gameObject.transform.position = new Vector2(gameObject.transform.position.x, difference);
            }
        }
        
        public override float[] ProjectPointsOntoSeperatingAxis(Vector2 seperatingAxis)
        {
            Vector2 middle = new Vector2(gameObject.transform.position.x, gameObject.transform.position.y);
            float projectedValue = Vector2.Dot(middle, seperatingAxis);
            float projectedValueRadiusPositive = projectedValue + radius;
            float projectedValueRadiusNegative = projectedValue - radius;
            float[] values = { projectedValueRadiusNegative, projectedValueRadiusPositive };
            Array.Sort(values);
            return new []{projectedValueRadiusPositive, projectedValueRadiusNegative};
        }

        public static CircleCollider2D CreateCircleCollider2D(Vector2 spawnPosition, float radius, [CanBeNull]SpriteMover mover)
        {
            CircleCollider2D collider = Instantiate(new GameObject()).AddComponent<CircleCollider2D>();
            return null;
        }
        
    }
}