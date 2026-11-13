using System;
using CustomUtility;
using UnityEngine;
using Vectors;

[RequireComponent(typeof(VectorRenderer))]
public class SpriteNormalsDrawer : MonoBehaviour
{
    [SerializeField] private CustomBoundsCollider2D colliderBounds;
    [SerializeField] private VectorRenderer vectorRenderer;
    private Vector2[] normals;
    private void Awake()
    {
        CheckReferences();
        if (colliderBounds != null)
        {
            Debug.Log($"not null!");
            normals = colliderBounds.RotatedFaceNormals;
        }
        else normals = Array.Empty<Vector2>();
    }

    private void CheckReferences()
    {
        ReferenceValidator.CheckComponentForNull(ref colliderBounds, gameObject, nameof(colliderBounds));
        ReferenceValidator.CheckComponentForNull(ref vectorRenderer, gameObject, nameof(vectorRenderer));
    }

    private void Update()
    {
        Vector2 origin = colliderBounds.gameObject.transform.position;
        using (vectorRenderer.Begin())
        {
            for (int i = 0; i < normals.Length; i++)
            {
                vectorRenderer.Draw(origin, origin + normals[i], Color.red);
            }
        }
    }
    
}