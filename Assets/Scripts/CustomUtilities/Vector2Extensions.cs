using UnityEngine;
using Random = System.Random;

namespace CustomUtility
{
    public static class Vector2Extensions
    {
        /// <summary>
        /// clamps the X and Y value of a Vector2. The min vector establishes the minimum x and y values respectively.
        /// Max vector establishes the maximum x and y values respectively
        /// </summary>
        /// <param name="currentVector">Vector to clamp</param>
        /// <param name="min">minimum x and y values</param>
        /// <param name="max">maximum x and y values</param>
        public static Vector2 Clamp(this Vector2 currentVector, Vector2 min, Vector2 max)
        {
            currentVector.x = Mathf.Clamp(currentVector.x, min.x, max.x);
            currentVector.y = Mathf.Clamp(currentVector.y, min.y, max.y);
            return currentVector;
        }

        /// <summary>
        /// Constructs a randomized vector based on a min and max Vector provided by the user
        /// </summary>
        /// <param name="currentVector">Used to make method act as an extension. This parameter is useless here</param>
        /// <param name="minVal">Minimum value the vector will have</param>
        /// <param name="maxVal">Maximum value the vector will have</param>
        /// <param name="rand">Randomize class used for getting random values. Can be left null but providing a value is recommended</param>
        /// <returns>Randomized Vector</returns>
        public static Vector2 RandomizeVector(this Vector2 currentVector, Vector2 minVal, Vector2 maxVal,
            Random rand = null)
        {
            Random localRand = rand ?? new Random();
            return new Vector2(localRand.RangeFloat(minVal.x, maxVal.x), localRand.RangeFloat(minVal.y, maxVal.y));
        }

        public static void RandomizeVectorRef(this ref Vector2 currentVector, Vector2 minVal, Vector2 maxVal, Random rand = null)
        {
            Random localRand = rand ?? new Random();
            currentVector = new Vector2(localRand.RangeFloat(minVal.x, maxVal.x), localRand.RangeFloat(minVal.y, maxVal.y));
        }

        public static Vector2 RotateAroundPoint(this Vector2 currentVector, Vector2 point, float angle = 0f)
        {
            // row major matrix
            Matrix2x2 rotationMatrix = new Matrix2x2(
                Mathf.Cos(angle), Mathf.Sin(angle),
                -Mathf.Sin(angle), Mathf.Cos(angle));
            Vector2 diff = currentVector - point;
            Vector2 rotatedDiff = diff * rotationMatrix;
            return rotatedDiff + point;
        }

        public static Vector2 Perpendicular(this Vector2 lhs)
        {
            return new Vector2(-lhs.y, lhs.x);
        }

        /// <summary>
        /// Creates a new vector that points the direction from specified vector to a different point.
        /// If point isnt specified the default value (0,0) will be used which makes  it so resulting
        /// is pointing towards the origin
        /// </summary>
        /// <param name="vector">Vector to get the starting direction of</param>
        /// <param name="point">Vector to where the resulting vector shall point</param>
        /// <returns>Vector point towards <paramref name="point"/>></returns>
        public static Vector2 PointTowardsPoint(this Vector2 vector, Vector2 point = default)
        {
            return point - vector;
        }

        public static Vector2 TripleCrossProduct(this Vector2 newVector, Vector3 oldVector)
        {
            Vector3 difference = oldVector - (Vector3)newVector;
            Vector3 toOrigin = -newVector;
            Vector3 tripleCross = Vector3.Cross(Vector3.Cross(difference, toOrigin), difference);
            return tripleCross;
        }

        public static Vector2 TripleCrossProduct(this Vector2 v1, Vector2 v2, Vector2 v3)
        {
            return Vector3.Cross(Vector3.Cross(v1, v2), v3);
        }
        

    }
}