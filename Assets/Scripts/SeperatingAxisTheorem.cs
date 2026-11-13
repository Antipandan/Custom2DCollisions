using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CustomUtility;
using DefaultNamespace;
using UnityEngine;

public static class SeperatingAxisTheorem
{
    private const float collisionTolerance = 0.001f;

    public static float CollisionTolerance
    {
        get => collisionTolerance;
    }

    public static bool CheckSeperatingAxisTheorem(CustomBoundsCollider2D collider1, CustomBoundsCollider2D collider2)
    {
        HashSet<Vector2> seperatingAxis = new HashSet<Vector2>();
        List<Vector2> axis = new List<Vector2>();
        bool collider1Circle = IsCircleSubtype(ref collider1);
        bool collider2Circle = IsCircleSubtype(ref collider2);
        if (collider1Circle)
        {
            // detta känns väldigt fel
            CustomBoundsCollider2DCircle circleCollider2D = (CustomBoundsCollider2DCircle)collider1;
            HandleCircleSubtype(circleCollider2D, collider2, ref seperatingAxis, ref axis);        
        }
        else if (collider2Circle)
        {
            CustomBoundsCollider2DCircle circleCollider2D = (CustomBoundsCollider2DCircle)collider2;
            HandleCircleSubtype(circleCollider2D, collider1, ref seperatingAxis, ref axis);
        }

        if (collider1Circle || collider2Circle)
        {
            for (int i = 0; i < axis.Count; i++)
            {
                Vector2 currentSeperatingAxis = axis[i];
            }
        }
        else
        {
            HandleGeneralConvexShape(collider1, collider2, ref seperatingAxis, ref axis);
            
        }

        return true;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool CheckSeperatingAxisTheorem(CollisionPairs pair1)
    {
        return CheckSeperatingAxisTheorem(pair1.Collider1, pair1.Collider2);
    }
    
    private static Vector2 GetVectorMinMax

    private static void ProjectCircleToAxis(CustomBoundsCollider2DCircle circleCollider, Vector2 axis)
    {
        
    }

    private static bool IsCircleSubtype(ref CustomBoundsCollider2D collider)
    {
        return collider is CustomBoundsCollider2DCircle;
    }

    private static void TryAddNewAxis(Vector2 axis, ref HashSet<Vector2> seperatingAxis, ref List<Vector2> axisList)
    {
        if (seperatingAxis.Add(axis))
        {
            axisList.Add(axis);
        }
    }

    private static void HandleCircleSubtype(CustomBoundsCollider2DCircle circleCollider,
        CustomBoundsCollider2D collider, ref HashSet<Vector2> seperatingAxis, ref List<Vector2> axisList)
    {
        Vector2 difference = circleCollider.transform.position - collider.transform.position;
        Vector2 axis = Vector2.Perpendicular(difference.normalized);
        ClearAddAxis(axis, ref seperatingAxis, ref axisList);
        for (int i = 0; i < collider.RotatedFaceNormals.Length; i++)
        {
            Vector2 localAxis = collider.RotatedFaceNormals[i];
            TryAddNewAxis(localAxis, ref seperatingAxis, ref axisList);
        }
    }

    private static void HandleGeneralConvexShape(CustomBoundsCollider2D collider1, CustomBoundsCollider2D collider2,
        ref HashSet<Vector2> seperatingAxis, ref List<Vector2> axisList)
    {
        AddNormalAxis(collider1, ref seperatingAxis, ref axisList);
        AddNormalAxis(collider2, ref seperatingAxis, ref axisList);
    }

    private static void AddNormalAxis(CustomBoundsCollider2D collider, ref HashSet<Vector2> seperatingAxis,
        ref List<Vector2> axisList)
    {
        for (int i = 0; i < collider.RotatedFaceNormals.Length; i++)
        {
            Vector2 localAxis = collider.RotatedFaceNormals[i].Perpendicular();
            TryAddNewAxis(localAxis, ref seperatingAxis, ref axisList);
        }
    }
    

    private static void AddAxis(CustomBoundsCollider2D collider, ref HashSet<Vector2> seperatingAxis, ref List<Vector2> axisList)
    {
        for (int i = 0; i < collider.RotatedFaceNormals.Length; i++)
        {
            Vector2 axis = collider.RotatedFaceNormals[i];
            TryAddNewAxis(axis, ref seperatingAxis, ref axisList);
        }
    }

    private static void ClearAddAxis(Vector2 axis, ref HashSet<Vector2> seperatingAxis, ref List<Vector2> axisList)
    {
        seperatingAxis.Clear();
        axisList.Clear();
        seperatingAxis.Add(axis);
        axisList.Add(axis);
    }
    
}