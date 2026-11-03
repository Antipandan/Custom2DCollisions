using UnityEngine;

namespace CustomUtility.CopyComponent
{
    public static class CapsuleCollider2DCopy
    {
        /// <summary>
        /// Copies the value of get / set properties that are present on source type into instance of target of same type
        /// </summary>
        /// <param name="source">Component to copy from</param>
        /// <param name="target">Component to paste values to</param>
        public static void CopyCapsuleCollider2D(this CapsuleCollider2D source, CapsuleCollider2D target)
        {
            source.CopyCollider2D(target);
            target.direction = source.direction;
            target.size = source.size;
        }
    }
}