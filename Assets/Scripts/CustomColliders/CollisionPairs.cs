using System;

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
        return lhs.Equals(rhs);
    }

    public static bool operator !=(CollisionPairs lhs, CollisionPairs rhs)
    {
        return lhs.collider1 != rhs.collider1 || lhs.collider2 != rhs.collider2;
    }
        
    public bool Equals(CollisionPairs other)
    {
        return (collider1 == other.collider1 && collider2 == other.collider2) ||
               (collider2 == other.collider2 && collider1 == other.collider1);
    }

    public override bool Equals(object obj)
    {
        // Rider generated
        return obj is CollisionPairs other && Equals(other);
    }

    public override int GetHashCode()
    {
        // Rider generated
        return HashCode.Combine(collider1, collider2);
    }
}