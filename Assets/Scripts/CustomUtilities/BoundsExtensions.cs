using UnityEngine;

namespace CustomUtility
{
    public static class BoundsExtensions
    {
        public static Bounds ZeroBounds(this Bounds bounds)
        {
            return new Bounds(Vector3.zero, Vector3.zero);
        }
    }
}