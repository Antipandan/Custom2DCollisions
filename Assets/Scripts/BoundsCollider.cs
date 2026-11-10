using UnityEngine;
using System;
using CustomUtility;
using DefaultNamespace;

public sealed class BoundsCollider : Singleton<BoundsCollider>
{
    [SerializeField] private BoxCollider2D boxCollider2D;
    [SerializeField] private bool drawBounds = true;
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
        drawBounds &= boxCollider2D != null;
        // detta är inte den bästa lösningen känner jag men ren implementation är inte det viktigaste nu.
        CustomBoundsCollider2D.BoundsCollider = this;
    }

    private void OnDrawGizmos()
    {
        if (!drawBounds) return;
        Bounds bounds = boxCollider2D.bounds;
        Bounds testbounds = new Bounds(bounds.center, new Vector3(bounds.size.x, bounds.size.y, 10f));
        testbounds.DrawAABBOutlineGizmo2D();
    }

    private void CheckReferences()
    {
        ReferenceValidator.CheckComponentForNull(ref boxCollider2D, gameObject, nameof(boxCollider2D));
    }
}