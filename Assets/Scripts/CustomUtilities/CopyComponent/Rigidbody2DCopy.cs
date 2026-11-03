using UnityEngine;

namespace CustomUtility.CopyComponent
{
    public static class Rigidbody2DCopy
    {
        /// <summary>
        /// Copies the value of get / set properties that are present on source type into instance of target of same type
        /// </summary>
        /// <param name="source">Component to copy from</param>
        /// <param name="target">Component to paste values to</param>
        public static void CopyRigidbody2D(this Rigidbody2D source, Rigidbody2D target)
        {
            target.angularDamping = source.angularDamping;
            target.angularVelocity = source.angularVelocity;
            target.bodyType = source.bodyType;
            target.centerOfMass = source.centerOfMass;
            target.collisionDetectionMode = source.collisionDetectionMode;
            target.constraints = source.constraints;
            target.excludeLayers = source.excludeLayers;
            target.freezeRotation = source.freezeRotation;
            target.gravityScale = source.gravityScale;
            target.includeLayers = source.includeLayers;
            target.inertia = source.inertia;
            target.interpolation = source.interpolation;
            target.linearVelocity = source.linearVelocity;
            target.mass = source.mass;
            target.position = source.position;
            target.rotation = source.rotation;
            target.sharedMaterial = source.sharedMaterial;
            target.sleepMode = source.sleepMode;
            target.totalForce = source.totalForce;
            target.totalTorque = source.totalTorque;
            target.useAutoMass = source.useAutoMass;
            target.useFullKinematicContacts = source.useFullKinematicContacts;
        }   
    }
}