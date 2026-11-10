using UnityEngine;

namespace CustomUtility
{
    public static class BoundsExtensions
    {
        /// <summary>
        /// Returns a new Bounds that is of size zero. To be used as a default value.
        /// This is probably the same as default(bounds) but sounds cooler
        /// </summary>
        public static Bounds ZeroBounds(this Bounds bounds)
        {
            return ZeroBounds();
        }

        /// <summary>
        /// Returns a new Bounds that is of size zero. To be used as a default value.
        /// This is probably the same as default(bounds) but sounds cooler
        /// </summary>
        public static Bounds ZeroBounds()
        {
            return new Bounds(Vector3.zero, Vector3.zero);
        }
        
        /// <summary>
        /// Used to draw the bounds of something as a gizmo. Use this method under event function OnGizmo...
        /// Intended to be used in 2D projects
        /// </summary>
        /// <param name="bounds">Bounds to draw outline around</param>
        public static void DrawAABBOutlineGizmo2D(this Bounds bounds)
        {
            // First this method was inlined here, but it didn't make sense so now there are two of them???
            DrawAABBOutlineGizmos2D(bounds);
        }

        /// <summary>
        /// Used to draw the bounds of something as a gizmo. Use this method under event function OnGizmo...
        /// </summary>
        /// <param name="bounds">Bounds to draw outline around</param>
        public static void DrawAABBOutlineGizmo3D(this Bounds bounds)
        {
            // First this method was inlined here, but it didn't make sense so now there are two of them???
            DrawAABBOutlineGizmos3D(bounds);
        }

        /// <summary>
        /// Used to draw the bounds of something as a gizmo. Use this method under event function OnGizmo...
        /// Intended to be used in 2D projects
        /// </summary>
        /// <param name="bounds">Bounds to draw outline around</param>
        public static void DrawAABBOutlineGizmos2D(Bounds bounds)
        {
            Vector2 bottomLeft = bounds.min;
            Vector2 topRight = bounds.max;
            Vector2 topLeft = new Vector2(bottomLeft.x, topRight.y);
            Vector2 bottomRight = new Vector2(topRight.x, bottomLeft.y);
            
            Gizmos.DrawLine(bottomLeft, topLeft); // left
            Gizmos.DrawLine(topLeft, topRight); // up
            Gizmos.DrawLine(topRight, bottomRight); // right
            Gizmos.DrawLine(bottomRight, bottomLeft); // bottom
        }

        /// <summary>
        /// Used to draw the bounds of something as a gizmo. Use this method under event function OnGizmo...
        /// </summary>
        /// <param name="bounds">Bounds to draw outline around</param>
        public static void DrawAABBOutlineGizmos3D(Bounds bounds)
        {
            Vector3 bottomLeftFront = bounds.min;
            Vector3 topRightBack = bounds.max;

            Vector3 bottomRightFront = new Vector3(topRightBack.x, bottomLeftFront.y, bottomLeftFront.z);
            Vector3 bottomRightBack = new Vector3(topRightBack.x, bottomLeftFront.y, topRightBack.z);
            
            Vector3 bottomLeftBack = new Vector3(bottomLeftFront.x, bottomLeftFront.y, topRightBack.z);
            Vector3 topLeftFront = new Vector3(bottomLeftFront.x, topRightBack.y, bottomLeftFront.z);
            
            Vector3 topRightFront = new Vector3(topRightBack.x, topRightBack.y, bottomLeftFront.z);
            Vector3 topLeftBack = new Vector3(bottomLeftFront.x, topRightBack.y, topRightBack.z);
            
            // front face
            Gizmos.DrawLine(bottomLeftFront, topLeftFront); // front left
            Gizmos.DrawLine(topLeftFront, topRightFront); // front top
            Gizmos.DrawLine(topRightFront, bottomRightFront); // front right
            Gizmos.DrawLine(bottomRightFront, bottomLeftFront); // front bottom
            
            // back face
            Gizmos.DrawLine(bottomLeftBack, topLeftBack); // back left
            Gizmos.DrawLine(topLeftBack, topRightBack); // back top
            Gizmos.DrawLine(topRightBack, bottomRightBack); // back right
            Gizmos.DrawLine(bottomRightBack, bottomLeftBack); // back bottom
            
            // side faces
            Gizmos.DrawLine(bottomLeftFront, bottomLeftBack); // side left bottom
            Gizmos.DrawLine(topLeftFront, topLeftBack); // side left top
            Gizmos.DrawLine(topRightFront, topRightBack); // side right top
            Gizmos.DrawLine(bottomRightFront, bottomRightBack); // side right bottom
        }
    }
}