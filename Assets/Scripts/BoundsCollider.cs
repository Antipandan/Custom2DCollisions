using UnityEngine;
using System;
using CustomUtility;
using DefaultNamespace;

public sealed class BoundsCollider : Singleton<BoundsCollider>
{
    [SerializeField] private BoxCollider2D boxCollider2D;
    [SerializeField] private bool drawBounds = true;
    private bool canDrawBounds = false;
    public Vector2 GetMaxPosition
    {
        get
        {
            if (boxCollider2D == null) return Vector2.zero;
            return boxCollider2D.bounds.max;
        }
    }

    public Vector2 GetMinPosition
    {
        get
        {
            if (boxCollider2D == null) return Vector2.zero;
            return boxCollider2D.bounds.min;
        }
    }
    
    protected override void Awake()
    {
        base.Awake();
        CheckReferences();
        canDrawBounds = boxCollider2D != null && drawBounds;
        // detta är inte den bästa lösningen känner jag men ren implementation är inte det viktigaste nu.
        CustomBoundsCollider2D.BoundsCollider = this;
    }

    private void OnDrawGizmos()
    {
        if (!canDrawBounds) return;
        Vector2 bottomLeft = GetMinPosition;
        Vector2 topRight = GetMaxPosition;
        Vector2 topLeft = new Vector2(bottomLeft.x, topRight.y);
        Vector2 BottomRight = new Vector2(topRight.x, bottomLeft.y);
        //Left most part
        Gizmos.DrawLine(bottomLeft, topLeft);
        // right most part
        Gizmos.DrawLine(BottomRight, topRight);
        // Top part
        Gizmos.DrawLine(topLeft, topRight);
        // Bottom part
        Gizmos.DrawLine(bottomLeft, BottomRight);
    }

    private void CheckReferences()
    {
        ReferenceValidator.CheckComponentForNull(ref boxCollider2D, gameObject, nameof(boxCollider2D));
    }
}