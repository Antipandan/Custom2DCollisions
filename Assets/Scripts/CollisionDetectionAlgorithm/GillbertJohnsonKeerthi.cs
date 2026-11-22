using System.Collections.Generic;
using UnityEngine;
using CustomUtility;
using Vectors;

namespace CollisionDetectionAlgorithm
{
    public static class GillbertJohnsonKeerthi
    {
        private const int maxIterations = 100;
        private static int maxNrIterations = 0;
        public static bool CheckGillbertJohnsonKeerthi(CollisionPairs colliders)
        {
            maxNrIterations = 0;
            Simplex points = new Simplex();
            Vector2 supportPoint = GetMaxMinkowskiPoint(colliders, new Vector2(-1, -1));
            points.Add(supportPoint);
            Vector2 searchDirection = supportPoint.PointTowardsPoint(Vector2.zero);
            while (maxNrIterations < maxIterations)
            {
                supportPoint = GetMaxMinkowskiPoint(colliders, searchDirection);
                if (!IsEligablePoint(supportPoint, searchDirection)) return false;
                points.Add(supportPoint);
                // Debug.Log($"supportPoints: {points[0]}, {points[1]}");
                if (CalculateNextPoint(ref points, ref searchDirection))
                {
                    Debug.Log($"collisions!");
                    Debug.Log($"iterations: {maxNrIterations}");
                    return true;
                }
                maxNrIterations++;
            }

            Debug.Log($"no collision!");
            return false;
        }

        private static bool IsEligablePoint(Vector2 pointToOrigin, Vector2 searchDirection)
        {
            return Vector2.Dot(pointToOrigin, searchDirection) >= 0;
        }

        private static Vector2 GetMaxMinkowskiPoint(CollisionPairs colliders, Vector2 direction)
        {
            return colliders.Collider1.GetSupportPoint(direction) - colliders.Collider2.GetSupportPoint(-direction);
        }

        private static bool CalculateNextPoint(ref Simplex points, ref Vector2 searchDirection)
        {
            if (points.Count <= 1) return false;
            if (points.Count == 2)
            {
                return HandleLine(ref points, ref searchDirection);
            }
            if (points.Count == 3)
            {
                return HandleTriangle(ref points, ref searchDirection);
            }

            return false;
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
            Vector2 c = points[0];
            Vector2 b = points[1];
            Vector2 a = points[2];
            // Debug.Log($"points: {points[0]}, {points[1]}, {points[2]}");

            Vector2 AB = b - a;
            Vector2 AC = c - a;
            Vector2 AO = -a;

            Vector2 perpAB = Vector3.Cross(Vector3.Cross(AC, AB), AB);
            Vector2 perpAC = Vector3.Cross(Vector3.Cross(AB, AC), AC);

            // Debug.Log($"perpAB: {perpAB.normalized}, Ao: {AO.normalized}");
            if (Vector2.Dot(perpAB.normalized, AO.normalized) > 0)
            {
                points.KeepNewestTwo();
                searchDirection = perpAB;
                return false;
            }
            
            // Debug.Log($"perpAC: {perpAC}, Ao: {AO}");

            if (Vector2.Dot(perpAC, AO) > 0)
            {
                points.KeepNewestTwo();
                searchDirection = perpAC;
                return false;
            }

            return true;

        }
    }
}