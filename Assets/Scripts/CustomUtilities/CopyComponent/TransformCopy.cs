using System;
using UnityEngine;

namespace CustomUtility.CopyComponent
{
    public static class TransformCopy
    {
        /// <summary>
        /// Copies the value of get / set properties that are present on source type into instance of target of same type
        /// </summary>
        /// <param name="source">Component to copy from</param>
        /// <param name="target">Component to paste values to</param>
        public static void CopyTransform(this Transform source, Transform target)
        {
            source.CopyPosition(target);
            source.CopyRotation(target);
            source.CopyScale(target);
        }

        private static void CopyPosition(this Transform source, Transform target)
        {
            target.position = source.position;
        }

        private static void CopyRotation(this Transform source, Transform target)
        {
            target.rotation = source.rotation;
        }

        private static void CopyScale(this Transform source, Transform target)
        {
            target.localScale = source.localScale;
        }
    }
}