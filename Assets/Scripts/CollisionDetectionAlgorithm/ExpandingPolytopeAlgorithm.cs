using System.Collections.Generic;
using UnityEngine;
using CustomUtility;
using NUnit.Framework.Constraints;

namespace CollisionDetectionAlgorithm
{
    internal static class ExpandingPolytopeAlgorithm
    {

        internal static void EPA(Simplex triangle, CollisionPairs colliders)
        {
            EPA(triangle, colliders.Collider1, colliders.Collider2);
        }

        internal static void MoveShapes(CustomBoundsCollider2D collider1, CustomBoundsCollider2D collider2, float depth, Vector2 direction)
        {
            float halfDepth = depth / 2f;
            CustomBoundsCollider2D.CollisionResponse(collider1, collider2);
            Vector3 collider1MovementDirection = direction + direction * StaticCollisionData.Epsilon;
            Vector3 collider2MovementDirection = -(direction + direction * StaticCollisionData.Epsilon);
            collider1.transform.position += collider1MovementDirection * halfDepth;
            collider2.transform.position += collider2MovementDirection * halfDepth;
        }

        internal static void EPA(Simplex triangle, CustomBoundsCollider2D collider1, CustomBoundsCollider2D collider2)
        {
            int nrIterations = 0;
            List<Vector2> vertices = new List<Vector2>(triangle.Points);
            while (nrIterations < GillbertJohnsonKeerthi.maxIterations)
            {
                CollisionData closestEdgeNormal = FindClosestEdge(vertices);
                Vector2 newSupportPoint = GillbertJohnsonKeerthi.GetMaxMinkowskiPoint(collider1, collider2, closestEdgeNormal.minNormal);
                float distance = Vector2.Dot(newSupportPoint, closestEdgeNormal.minNormal);
                MoveShapes(collider1, collider2, distance, closestEdgeNormal.minNormal);
                return;
                if (Mathf.Abs(-distance + closestEdgeNormal.minDistance) < StaticCollisionData.Epsilon)
                {

                } 
                vertices.Insert(closestEdgeNormal.minIndex,  closestEdgeNormal.minNormal);
                nrIterations++;
            }
        }

        internal static CollisionData FindClosestEdge(List<Vector2> triangle)
        {
            float distance = float.MaxValue;
            CollisionData collisionData = new CollisionData();
            for (int i = 0; i < triangle.Count; i++)
            {
                int j = (i + 1) % (triangle.Count);
                Vector2 point1 = triangle[i];
                Vector2 point2 = triangle[j];
                
                Vector2 difference = point2 - point1;
                Vector2 toOrigin = -point1;

                Vector2 edgeNormal = difference.TripleCrossProduct(toOrigin, difference).normalized;
                float currentDistance = Vector2.Dot(point1, edgeNormal);
                if (currentDistance < distance)
                {
                    collisionData = new CollisionData
                    {
                        minIndex = j,
                        minDistance = currentDistance,
                        minNormal = edgeNormal
                    };
                }
            }

            return collisionData;
        }
    }

    internal struct CollisionData
    {
        public int minIndex;
        public float minDistance;
        public Vector2 minNormal;

        private CollisionData(int minIndex, float minDistance, Vector2 minNormal)
        {
            this.minIndex = minIndex;
            this.minDistance = minDistance;
            this.minNormal = minNormal;
        }
        
    }
}