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
            CustomBoundsCollider2D.CollisionResponse(collider1, collider2, direction);
            collider1.transform.position += (Vector3)collider1.SpriteMover.MovementDirection * (halfDepth + StaticCollisionData.Epsilon);
            collider2.transform.position += (Vector3)collider2.SpriteMover.MovementDirection * (halfDepth + StaticCollisionData.Epsilon);
        }

        internal static void EPA(Simplex triangle, CustomBoundsCollider2D collider1, CustomBoundsCollider2D collider2)
        {
            int nrIterations = 0;
            List<Vector2> vertices = new List<Vector2>(triangle.Points);
            while (nrIterations < GillbertJohnsonKeerthi.maxIterations)
            {
                CollisionData closestEdgeNormal = FindClosestEdge(vertices);
                Debug.Log($"closest edge normal: {closestEdgeNormal.minNormal}");
                Debug.Log($"vertex indices: j: {closestEdgeNormal.minIndex}, i: {closestEdgeNormal.minIndex - 1}");
                Vector2 newSupportPoint = GillbertJohnsonKeerthi.GetMaxMinkowskiPoint(collider1, collider2, closestEdgeNormal.minNormal);
                float distance = Vector2.Dot(newSupportPoint, closestEdgeNormal.minNormal);
                if (distance - closestEdgeNormal.minDistance <= StaticCollisionData.Epsilon * 10)
                {
                    MoveShapes(collider1, collider2, distance, closestEdgeNormal.minNormal);
                    return;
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

                Vector2 edgeNormal = new Vector2(difference.y, -difference.x).normalized;
                float currentDistance = Vector2.Dot(point1, edgeNormal);
                if (currentDistance < 0)
                {
                    currentDistance *= -1;
                    edgeNormal *= -1;
                }
                if (currentDistance < distance)
                {
                    distance = currentDistance;
                    collisionData = new CollisionData
                    {
                        minIndex = j,
                        minDistance = distance,
                        minNormal = edgeNormal.normalized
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
    }
}