using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CustomUtility;
using UnityEngine;
public abstract class CustomBoundsCollider2D : MonoBehaviour
{
    [SerializeField] protected SpriteMover spriteMover;
    [SerializeField] protected bool drawAABBOutline = false;
    protected const float kEpsilon = 0.0001f;
    protected static BoundsCollider boundsCollider;
    protected Vector2[] faceNormals = new []{Vector2.up};
    protected Vector2 OBBExtents;
    
    public static BoundsCollider BoundsCollider
    {
        get => boundsCollider;
        set => boundsCollider = value;
    }

    public Vector2[] FaceNormals
    {
        get => faceNormals;
    }
    
    public Vector2[] RotatedFaceNormals
    {
        get => UpdateFaceNormals();
    }

    public SpriteMover SpriteMover
    {
        get => spriteMover;
    }

    public Vector2 MovementDirection
    {
        get => spriteMover.MovementDirection;
        set => spriteMover.MovementDirection = value;
    }
    

    protected virtual void Awake()
    {
        CheckReferences();
        UpdateFaceNormals();
        Quaternion oldRotation = gameObject.transform.rotation;
        gameObject.transform.rotation = Quaternion.identity;
        OBBExtents = spriteMover.SpriteBounds.extents;
        gameObject.transform.rotation = oldRotation;
    }
    

    protected virtual void Update()
    {
        CheckCollisionBounds();
    }

    protected virtual void OnDrawGizmos()
    {
        // we cant use aabb here because it loads in awake which isn't initalized in editor edit mode
        if (drawAABBOutline) spriteMover.SpriteBounds.DrawAABBOutlineGizmo2D();
    }
    
    protected virtual void CheckReferences()
    {
        // short cut making this property static
        if (boundsCollider == null) boundsCollider = FindAnyObjectByType<BoundsCollider>();
        if (boundsCollider == null) Logging.LogRegularStringMessage($"{nameof(boundsCollider)} not found", ErrorSeverity.Warning);
        ReferenceValidator.CheckComponentForNull(ref spriteMover, gameObject, nameof(spriteMover));
    }

    // ReSharper disable once MemberCanBePrivate.Global
    public void FlipXMovement()
    {
        Vector2 oldDirection = spriteMover.MovementDirection;
        spriteMover.MovementDirection = new Vector2(oldDirection.x * -1, oldDirection.y);
    }

    // ReSharper disable once MemberCanBePrivate.Global
    public void FlipYMovement()
    {
        Vector2 oldDirection = spriteMover.MovementDirection;
        spriteMover.MovementDirection = new Vector2(oldDirection.x, oldDirection.y * -1);
    }

    public static void CollisionResponse(CustomBoundsCollider2D collider1, CustomBoundsCollider2D collider2)
    {
        // Debug.Log($"movement directions: {collider1.MovementDirection} : {collider2.MovementDirection}");
        if ((Vector2.Dot(collider1.MovementDirection * collider1.spriteMover.magnitude, collider2.MovementDirection * collider2.spriteMover.magnitude) > 0))
        {
            if (collider1.spriteMover.magnitude >= collider2.spriteMover.magnitude) collider1.FlipMovement();
            else collider2.FlipMovement();  
        }
        else
        {
            // Debug.Log($"opposite movement directions!");
            collider1.FlipMovement();
            collider2.FlipMovement();
        }
    }

    public static void CollisionResponse(CustomBoundsCollider2D collider1, CustomBoundsCollider2D collider2,
        Vector2 direction)
    {
        Debug.Log($"direction: {direction}");
        // Debug.Log($"movement directions: {collider1.MovementDirection} : {collider2.MovementDirection}");
        if ((Vector2.Dot(collider1.MovementDirection * collider1.spriteMover.magnitude, collider2.MovementDirection * collider2.spriteMover.magnitude) > 0))
        {
            if (collider1.spriteMover.magnitude >= collider2.spriteMover.magnitude) collider1.MovementDirection = direction;
            else collider2.MovementDirection = direction;  
        }
        else
        {
            // Debug.Log($"opposite movement directions!");
            collider1.MovementDirection = direction;
            collider2.MovementDirection = -direction;
        }
    }
    
    public void FlipMovementRelative(CustomBoundsCollider2D other)
    {
        int sign = (((int)Mathf.Sign(spriteMover.magnitude) * (int)Mathf.Sign(other.spriteMover.magnitude) >> 31) & 0b1) == 1 ? 1 : -1;
        Vector2 currentDirection = spriteMover.MovementDirection;
        Vector2 direction = -(gameObject.transform.position - other.transform.position);
        direction = direction.normalized;
        spriteMover.MovementDirection = -(Vector2.Dot(direction, currentDirection) * currentDirection) * sign;
    }

    public void FlipMovement()
    {
        spriteMover.MovementDirection *= -1;
    }

    protected virtual void CheckCollisionBounds()
    {
        // spaghetti but computer like I think!
        Vector2 minPosition = boundsCollider.GetMinPosition;
        Vector2 maxPosition = boundsCollider.GetMaxPosition;
        Bounds shapeBounds = spriteMover.SpriteRenderer.bounds;
        float radius = shapeBounds.extents.x;
        if (gameObject.transform.position.x + radius >= maxPosition.x)
        {
            float difference = maxPosition.x - radius - kEpsilon;
            FlipXMovement();
            gameObject.transform.position = new Vector2(difference, gameObject.transform.position.y);
        }

        else if (gameObject.transform.position.x - radius <= minPosition.x)
        {
            float difference = minPosition.x + radius + kEpsilon;
            FlipXMovement();
            gameObject.transform.position = new Vector2(difference, gameObject.transform.position.y);
        }

        if (gameObject.transform.position.y + radius >= maxPosition.y)
        {

            float difference = maxPosition.y - radius - kEpsilon;
            FlipYMovement();
            gameObject.transform.position = new Vector2(gameObject.transform.position.x, difference);
        }

        else if (gameObject.transform.position.y - radius <= minPosition.y)
        {
            float difference = minPosition.y + radius + kEpsilon;
            FlipYMovement();
            gameObject.transform.position = new Vector2(gameObject.transform.position.x, difference);
        }
    }

    /// <summary>
    /// Returns the min and max values that are projected onto a seperating axis.
    /// Values will be sorted from minimum to maximum. Number of values depends on
    /// the shape being checked for collision. Get minimum by indexing the first value
    /// and the biggest by indexing into lenght of array - 1
    /// </summary>
    /// <param name="separatingAxis">Seperating axis where points will be projected onto</param>
    public abstract float[] ProjectPointsOntoSeparatingAxis(Vector2 separatingAxis);
    
    public abstract void ProjectPointsOntoSeparatingAxis(Vector2 separatingAxis, out float min, out float max);

    /// <summary>
    /// To be used when calculating collision detection with GJK.
    /// </summary>
    /// <param name="direction"></param>
    /// <returns></returns>
    public abstract Vector2 GetSupportPoint(Vector2 direction, Vector2 center = default);

    public virtual void BuildCustomCollider()
    {
        
    }

    private Vector2[] UpdateFaceNormals()
    {
        Vector2[] result = new Vector2[faceNormals.Length];
        if (faceNormals == null || faceNormals.Length <= 0) return null;
        for (int i = 0; i < faceNormals.Length; i++)
        {
            result[i] = faceNormals[i] * Matrix2x2.ConstructRotationMatrixDegrees(gameObject.transform.rotation.eulerAngles.z);
        }
        return result;
    }
    
    public virtual void Randomize(System.Random rand)
    {
        if (rand == null) return;
        this.drawAABBOutline = false;
        Vector2 oldMovementDirection = this.MovementDirection;
        this.MovementDirection = oldMovementDirection.RandomizeVector(Vector2.one, Vector2.one * 10f);
        this.spriteMover.magnitude = rand.RangeFloat(1f, 30f);
    }
    
}