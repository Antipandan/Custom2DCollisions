using UnityEngine;

namespace CustomUtility.CopyComponent
{
    public static class Collider2DCopy
    {
        /// <summary>
        /// Copies the value of get / set properties that are present on source type into instance of target of same type
        /// </summary>
        /// <param name="source">Component to copy from</param>
        /// <param name="target">Component to paste values to</param>
        public static void CopyCollider2D(this Collider2D source, Collider2D target)
        {
            target.callbackLayers = source.callbackLayers;
            target.compositeOperation = source.compositeOperation;
            target.offset = source.offset;
            target.contactCaptureLayers = source.contactCaptureLayers;
            target.density = source.density;
            target.excludeLayers = source.excludeLayers;
            target.compositeOrder = source.compositeOrder;
            target.isTrigger = source.isTrigger;
            target.forceReceiveLayers = source.forceReceiveLayers;
            target.forceSendLayers = source.forceSendLayers;
            target.includeLayers = source.includeLayers;
            target.sharedMaterial =  source.sharedMaterial;
            target.layerOverridePriority = source.layerOverridePriority;
            target.usedByEffector = source.usedByEffector;
        }
    }
}