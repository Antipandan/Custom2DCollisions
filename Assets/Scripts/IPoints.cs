using UnityEngine;

public interface IPoints
{
    public Vector2[] GetAllConvexPoints(Vector2 center = default);
    
    public Transform Transform { get; }
}