using UnityEngine;
using CustomUtility;

namespace CollisionDetectionAlgorithm
{
    public abstract class GillbertJohnsonKeerthi : BaseInformation
    {
        public static bool CheckGillbertJohnsonKeerthi(CollisionPairs colliders)
        {
            Vector2 searchDirection = Vector2.zero;
            Vector2 supportPoint = GetMaxMinkowskiPoint(colliders, Vector2.up);
            searchDirection = supportPoint.PointTowardsPoint();
            while (true)
            {
                supportPoint = GetMaxMinkowskiPoint(colliders, searchDirection);
            }
            return false;
        }

        private static Vector2 GetMaxMinkowskiPoint(CollisionPairs colliders, Vector2 direction)
        {
            return colliders.Collider1.GetSupportPoints(direction) - colliders.Collider2.GetSupportPoints(-direction);
        }
    }
}