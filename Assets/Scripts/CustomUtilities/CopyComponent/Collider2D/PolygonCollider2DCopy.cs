using UnityEngine;

namespace CustomUtility.CopyComponent
{
    public static class PolygonCollider2DCopy
    {
        /// <summary>
        /// Copies the value of get / set properties that are present on source type into instance of target of same type
        /// </summary>
        /// <param name="source">Component to copy from</param>
        /// <param name="target">Component to paste values to</param>
        public static void CopyPolygonCollider2D(this PolygonCollider2D source, PolygonCollider2D target)
        {
            source.CopyCollider2D(target);
            target.pathCount = source.pathCount;
            target.points = source.points;
            target.useDelaunayMesh = source.useDelaunayMesh;
        }
    }
}