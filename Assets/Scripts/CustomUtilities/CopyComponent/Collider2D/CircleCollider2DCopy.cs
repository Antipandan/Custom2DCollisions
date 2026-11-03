using UnityEngine;

namespace CustomUtility.CopyComponent
{
    public static class CircleCollider2DCopy
    {
        /// <summary>
        /// Copies the value of get / set properties that are present on source type into instance of target of same type
        /// </summary>
        /// <param name="source">Component to copy from</param>
        /// <param name="target">Component to paste values to</param>
        public static void CopyCircleCollider2D(this CircleCollider2D source, CircleCollider2D target)
        {
            source.CopyCollider2D(target);
            target.radius = source.radius;
        }
    }
}