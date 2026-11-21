using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CustomUtility;
using Unity.VisualScripting;
using UnityEngine;

namespace CollisionDetectionAlgorithm
{
    public abstract class SeperatingAxisTheorem : BaseInformation
{
    public static float CollisionTolerance
    {
        get => tolerance;
    }

    public static bool CheckSeparatingAxisTheorem(CustomBoundsCollider2D collider1, CustomBoundsCollider2D collider2)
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
        
        if (collider1Circle && !collider2Circle)
        {
            IPoints convexShape = collider2 as IPoints;
            CustomBoundsCollider2DCircle circleCollider = (CustomBoundsCollider2DCircle)collider1;
            HandleCircleConvexAxis(convexShape, circleCollider, ref seperatingAxis, ref axis);
        }
        
        else if (!collider1Circle && collider2Circle)
        {
            IPoints convexShape = collider1 as IPoints;
            CustomBoundsCollider2DCircle circleCollider2D = (CustomBoundsCollider2DCircle)collider2;
            HandleCircleConvexAxis(convexShape, circleCollider2D, ref seperatingAxis, ref axis);
        }

        if (collider1 is CustomBoundsCollider2DCircle circleCollider1 && collider2 is CustomBoundsCollider2DCircle circleCollider2)
        {
            CircleCircle(circleCollider1, circleCollider2, ref axis);
        }
        else
        {
            HandleGeneralConvexShape(collider1, collider2, ref seperatingAxis, ref axis);
        }

        return true;

        static void CircleCircle(CustomBoundsCollider2DCircle circleCollider1,
            CustomBoundsCollider2DCircle circleCollider2, ref List<Vector2> axisList)
        {
            for (int i = 0; i < axisList.Count; i++)
            {
                Vector2 currentSeparatingAxis = axisList[i];
                float[] projectedPoints1 = circleCollider1.ProjectPointsOntoSeparatingAxis(currentSeparatingAxis);
                float[] projectedPoints2 = circleCollider2.ProjectPointsOntoSeparatingAxis(currentSeparatingAxis);
                if (OverlapsCircle(projectedPoints1[0], projectedPoints2[0], projectedPoints1[1], projectedPoints2[1], out float overlapingAmount))
                {
                    float halfDisplacementAmount = overlapingAmount / 2f;
                    HandleFlippingMovement(circleCollider1, circleCollider2);
                    HandleDisplacingColliders(circleCollider1, circleCollider2, halfDisplacementAmount);
                    break;
                }
            }
        }
    }

    private static void HandleCircleConvexAxis(IPoints convexShape, CustomBoundsCollider2DCircle circleCollider,
        ref HashSet<Vector2> seperatingAxis, ref List<Vector2> axisList)
    {
        Vector2[] points = convexShape.GetAllConvexPoints();
        Vector2 closestConvexPoint = GetPointMinimumDistance(points, circleCollider).normalized.Perpendicular();
        TryAddNewAxis(closestConvexPoint, ref seperatingAxis, ref axisList);
        return;

        static Vector2 GetPointMinimumDistance(Vector2[] points, CustomBoundsCollider2DCircle circleCollider)
        {
            if (points == null || points.Length == 0) return Vector2.zero;
            Vector2 startingPoint = circleCollider.transform.position;
            Vector2 smallestDistance = points[0];
            for (int i = 0; i <= points.Length - 1; i++)
            {
                Vector2 currentPoint = points[i];
                if (Vector2.Distance(currentPoint, startingPoint) < Vector2.Distance(smallestDistance, startingPoint))
                {
                    smallestDistance = currentPoint;
                }
            } 
            return smallestDistance;
        }
    }
    
    private static void HandleGeneralConvexShape(CustomBoundsCollider2D collider1, CustomBoundsCollider2D collider2,
        ref HashSet<Vector2> seperatingAxis, ref List<Vector2> axisList)
    {
        AddNormalAxis(collider1, ref seperatingAxis, ref axisList);
        AddNormalAxis(collider2, ref seperatingAxis, ref axisList);
        int overlappingAxis = 0;
        for (int i = 0; i < axisList.Count; i++)
        {
            Vector2 currentSeparatingAxis = axisList[i];
            using (CollisionDetection.Instance.renderer.Begin())
            {
                CollisionDetection.Instance.renderer.Draw(Vector3.zero, currentSeparatingAxis, Color.greenYellow);
            }
            float[] projectedPoints1 = collider1.ProjectPointsOntoSeparatingAxis(currentSeparatingAxis);
            float[] projectedPoints2 = collider2.ProjectPointsOntoSeparatingAxis(currentSeparatingAxis);
            if (OverlapsCircle(projectedPoints1[0], projectedPoints2[0], projectedPoints1[^1], projectedPoints2[^1], out float overlapingAmount))
            {
                overlappingAxis++;
            }
            else return;
            
        }
        if (overlappingAxis == axisList.Count) Debug.Log($"collision!");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool CheckSeparatingAxisTheorem(CollisionPairs pair1)
    {
        return CheckSeparatingAxisTheorem(pair1.Collider1, pair1.Collider2);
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
        Vector2 axis = difference.normalized.Perpendicular();
        TryAddNewAxis(axis, ref seperatingAxis, ref axisList);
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

    private static void ClearAddAxis(Vector2[] newAxis, ref HashSet<Vector2> separatingAxis, ref List<Vector2> axisList)
    {
        separatingAxis.Clear();
        axisList.Clear();
        separatingAxis.AddRange(newAxis);
        axisList.AddRange(newAxis);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool OverlapsCircle(float min1, float min2, float max1, float max2, out float amount)
    {
        // holy spaghetti in esscence checks if a range of numbers is inside another range of numbers e.g is the numbers 1-2 inside 1.5 and 3? 
        float localMin1 = MathF.Min(min1, max1);
        float localMin2 = Mathf.Min(min2, max2);
        float localMax1 = Mathf.Max(max1, min1);
        float localMax2 = Mathf.Max(max2, min2);
        float difference1 = localMax1 - localMin1;
        float difference2 = localMax2 - localMin2;

        if (localMin2 >= localMin1 && localMin2 <= localMin1 + difference1)
        {
            amount = localMin2 - localMin1;
            return true;
        }

        if (localMax2 >= localMin1 && localMax2 <= localMin1 + difference1)
        {
            amount = localMax2 - localMin1;
            return true;
        }

        if (localMin1 >= localMin2 && localMin1 <= localMin2 + difference2)
        {
            amount = localMin1 - localMin2;
            return true;
        }

        if (localMax1 >= localMin2 && localMax1 <= localMin2 + difference2)
        {
            amount = localMax1 - localMin2;
            return true;
        }

        amount = 0;
        return false;
        
    }

    private static bool OverlapsConvex(float[] values1, float[] values2, out float amount)
    {
        amount = 0f;

        float min1 = GetMinMaxValue(values1, true, null); float min2 = GetMinMaxValue(values2, true, null);
        float max1 = GetMinMaxValue(values1, false, null); float max2 = GetMinMaxValue(values2, false, null);
        
        float localMin1 = MathF.Min(min1, max1);
        float localMin2 = MathF.Min(min2, max2);
        float localMax1 = Mathf.Max(min1, max1);
        float localMax2 = Mathf.Max(max1, min2);
        Debug.Log($"range 1: {min1} - {max1}, range2: {min2} - {max2}");
        float difference1 = localMax1 - localMin1;
        float difference2 = localMax2 - localMin2;
        
        if (localMin2 >= localMin1 && localMin2 <= localMin1 + difference1)
        {
            amount = localMin2 - localMin1;
            return true;
        }

        if (localMax2 >= localMin1 && localMax2 <= localMin1 + difference1)
        {
            amount = localMax2 - localMin1;
            return true;
        }

        if (localMin1 >= localMin2 && localMin1 <= localMin2 + difference2)
        {
            amount = localMin1 - localMin2;
            return true;
        }

        if (localMax1 >= localMin2 && localMax1 <= localMin2 + difference2)
        {
            amount = localMax1 - localMin2;
            return true;
        }
        
        return false;

        static float GetMinMaxValue(float[] values, bool getMin, float? val)
        {
            if (values.Length <= 0) return 0f;
            for (int i = 0; i < values.Length; i++)
            {
                if (getMin)
                {
                    if (val == null || values[i] < val) val = values[i];
                }
                else
                {
                    if (val == null || values[i] >= val) val = values[i];
                }
            }

            // ReSharper disable once MergeConditionalExpression
            return val == null ? 0f : val.Value;
        }
    }
    
    private static void HandleFlippingMovement(CustomBoundsCollider2D collider1, CustomBoundsCollider2D collider2)
    {
        Vector2 difference2 = (collider2.transform.position - collider1.transform.position);
        Vector2 difference1 = (collider1.transform.position - collider2.transform.position);
        collider1.MovementDirection = difference1;
        collider2.MovementDirection = difference2;
    }

    private static void HandleDisplacingColliders(CustomBoundsCollider2D collider1, CustomBoundsCollider2D collider2, float halfDisplacementAmount)
    {
        collider1.transform.position += (Vector3)collider1.MovementDirection * halfDisplacementAmount;
        collider2.transform.position += (Vector3)collider2.MovementDirection * halfDisplacementAmount;
    }

}
}