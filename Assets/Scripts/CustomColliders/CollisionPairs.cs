using System;

namespace DefaultNamespace
{
    public readonly struct CollisionPairs : IEquatable<CollisionPairs>
    {
        private readonly CustomBoundsCollider2D collider1;
        private readonly CustomBoundsCollider2D collider2;

        public CollisionPairs(CustomBoundsCollider2D collider1, CustomBoundsCollider2D collider2)
        {
            this.collider1 = collider1;
            this.collider2 = collider2;
        }
        
        public CustomBoundsCollider2D Collider1
        {
            get => collider1;
        }

        public CustomBoundsCollider2D Collider2
        {
            get => collider2;
        }

        public static bool operator ==(CollisionPairs lhs, CollisionPairs rhs)
        {
            return lhs.collider1 == rhs.collider1 && lhs.collider2 == rhs.collider2;
        }

        public static bool operator !=(CollisionPairs lhs, CollisionPairs rhs)
        {
            return lhs.collider1 != rhs.collider1 || lhs.collider2 != rhs.collider2;
        }
        
        public bool Equals(CollisionPairs other)
        {
            // Rider generated
            return Equals(collider1, other.collider1) && Equals(collider2, other.collider2);
        }

        public override bool Equals(object obj)
        {
            // Rider generated
            return obj is CollisionPairs other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(collider1, collider2);
        }
    }
}