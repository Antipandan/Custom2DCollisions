using UnityEngine;

namespace CustomUtility.CopyComponent
{
    public static class CustomCollider2DCopy
    {
        /// <summary>
        /// Copies the value of get / set properties that are present on source type into instance of target of same type.
        /// Note that this function copies only the base values seen in Collider2D
        /// </summary>
        /// <param name="source">Component to copy from</param>
        /// <param name="target">Component to paste values to</param>
        public static void CopyCustomCollider2D(this EdgeCollider2D source, EdgeCollider2D target)
        {
            source.CopyCollider2D(target);
        }
    }
}