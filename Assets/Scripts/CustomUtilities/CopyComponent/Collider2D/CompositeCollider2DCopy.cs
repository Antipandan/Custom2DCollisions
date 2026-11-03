using UnityEngine;

namespace CustomUtility.CopyComponent
{
    public static class CompositeCollider2DCopy
    {
        /// <summary>
        /// Copies the value of get / set properties that are present on source type into instance of target of same type
        /// </summary>
        /// <param name="source">Component to copy from</param>
        /// <param name="target">Component to paste values to</param>
        public static void CopyCompositeCollider2D(this CompositeCollider2D source, CompositeCollider2D target)
        {
            source.CopyCollider2D(target);
            target.edgeRadius = source.edgeRadius;
            target.generationType = source.generationType;
            target.geometryType = source.geometryType;
            target.offsetDistance = source.offsetDistance;
            target.useDelaunayMesh = source.useDelaunayMesh;
            target.vertexDistance = source.vertexDistance;
        }
    }
}