using UnityEngine;

namespace CustomUtility.CopyComponent
{
    public static class EdgeCollider2DCopy
    {
        /// <summary>
        /// Copies the value of get / set properties that are present on source type into instance of target of same type
        /// </summary>
        /// <param name="source">Component to copy from</param>
        /// <param name="target">Component to paste values to</param>
        public static void CopyEdgeCollider2D(this EdgeCollider2D source, EdgeCollider2D target)
        {
            source.CopyCollider2D(target);
            target.adjacentEndPoint = source.adjacentEndPoint;
            target.adjacentStartPoint = source.adjacentStartPoint;
            target.edgeRadius = source.edgeRadius;
            target.points = source.points;
            target.useAdjacentEndPoint = source.useAdjacentEndPoint;
            target.useAdjacentStartPoint = source.useAdjacentStartPoint;
        }
    }
}