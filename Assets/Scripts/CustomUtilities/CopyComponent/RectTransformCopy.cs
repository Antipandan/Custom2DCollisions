using System;
using UnityEngine;

namespace CustomUtility.CopyComponent
{
    public static class RectTransformCopy
    {
        /// <summary>
        /// Copies the value of get / set properties that are present on source type into instance of target of same type
        /// </summary>
        /// <param name="source">Component to copy from</param>
        /// <param name="target">Component to paste values to</param>
        public static void CopyRectTransform(this RectTransform source, RectTransform target)
        {
            source.CopyAnchor(target);
            source.CopyTransform(target);
        }

        private static void CopyAnchor(this RectTransform source, RectTransform target)
        {
            source.anchoredPosition = target.anchoredPosition;
            source.anchorMin = target.anchorMin;
            source.anchorMax = target.anchorMax;
        }

        private static void CopyTransform(this RectTransform source, RectTransform target)
        {
            target.position = source.position;
            target.anchoredPosition = source.anchoredPosition;
            target.rotation = source.rotation;
            target.position = source.position;
        }
    }
}