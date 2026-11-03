using UnityEngine;

namespace CustomUtility.CopyComponent
{
    public static class BoxCollider2DCopy
    {
        /// <summary>
        /// Copies the value of get / set properties that are present on source type into instance of target of same type
        /// </summary>
        /// <param name="source">Component to copy from</param>
        /// <param name="target">Component to paste values to</param>
        public static void CopyBoxCollider2D(this BoxCollider2D source, BoxCollider2D target)
        {
            source.CopyCollider2D(target);
            target.autoTiling = source.autoTiling;
            target.edgeRadius = source.edgeRadius;
            target.size = source.size;
        }
    }
}