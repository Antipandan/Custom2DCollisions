using System.Collections.Generic;
using UnityEngine;
using CustomUtility;

namespace CollisionDetectionAlgorithm
{
    public static class GillbertJohnsonKeerthi
    {
        public static bool CheckGillbertJohnsonKeerthi(CollisionPairs colliders)
        {
            Simplex points = new Simplex(3);
            Vector2 supportPoint = GetMaxMinkowskiPoint(colliders, Vector2.up);
            points[points.Count++] = supportPoint;
            Vector2 searchDirection = supportPoint.PointTowardsPoint(Vector2.zero);
            while (true)
            {
                supportPoint = GetMaxMinkowskiPoint(colliders, searchDirection);
                if (!IsEligablePoint(supportPoint, searchDirection)) return false;
                // C trick som jag testade i C#
                points[points.Count++] = supportPoint;
                if (CalculateNextPoint(ref points, ref searchDirection))
                {
                    return true;
                }
            }
            return false;
        }

        private static bool IsEligablePoint(Vector2 pointToOrigin, Vector2 searchDirection)
        {
            return Vector2.Dot(pointToOrigin, searchDirection) >= 0;
        }

        private static Vector2 GetMaxMinkowskiPoint(CollisionPairs colliders, Vector2 direction)
        {
            return colliders.Collider1.GetSupportPoints(direction) - colliders.Collider2.GetSupportPoints(-direction);
        }

        private static bool CalculateNextPoint(ref Simplex points, ref Vector2 searchDirection)
        {
            if (points.Count <= 1) return false;
            if (points.Count == 2)
            {
                return HandleLine(ref points, ref searchDirection);
            }
            return points.Count == 3 && HandleTriangle(ref points, ref searchDirection);
        }

        private static bool HandleLine(ref Simplex points, ref Vector2 searchDirection)
        {
            Vector2 oldPoint = points[0];
            Vector2 newPoint = points[1];
            
            Vector2 newNormal = newPoint.TripleCrossProduct(oldPoint);
            searchDirection = newNormal;
            return false;
        }

        private static bool HandleTriangle(ref Simplex points, ref Vector2 searchDirection)
        {
            Vector2 oldPoint = points[0];
            Vector2 middlePoint = points[1];
            Vector2 newPoint = points[2];
            Vector2 directionToOrigin = newPoint.PointTowardsPoint(Vector2.zero);

            Vector2 perpendicular1 = newPoint.TripleCrossProduct(middlePoint);
            Vector2 perpendicular2 = newPoint.TripleCrossProduct(oldPoint);

            if (Vector2.Dot(perpendicular1, directionToOrigin) > 0)
            {
                points.RemoveAt(2);
                searchDirection = perpendicular1;
                return false;
            }

            if (Vector2.Dot(perpendicular2, directionToOrigin) > 0)
            {
                points.RemoveAt(1);
                searchDirection = perpendicular2;
                return false;
            }

            return true;

        }
    }
}