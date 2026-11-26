using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CustomUtility;
using Unity.VisualScripting;
using UnityEngine;

namespace CollisionDetectionAlgorithm
{
    public static class SeperatingAxisTheorem
{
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
            int overlapingAxis = 0;
            float overlapingAmount = 0f;
            for (int i = 0; i < axisList.Count; i++)
            {
                Vector2 currentSeparatingAxis = axisList[i];
                circleCollider1.ProjectPointsOntoSeparatingAxis(currentSeparatingAxis, out float min1, out float max1);
                circleCollider2.ProjectPointsOntoSeparatingAxis(currentSeparatingAxis, out float min2, out float max2);
                if (Overlaps(min1, min2, max1, max2, out overlapingAmount))
                {
                    overlapingAxis++;
                }
            }

            if (overlapingAxis == axisList.Count)
            {
                Debug.Log($"collision between two circles!");
                float halfDisplacementAmount = overlapingAmount / 2f;
                CustomBoundsCollider2D.CollisionResponse(circleCollider1, circleCollider2);
                HandleDisplacingColliders(circleCollider1, circleCollider2, halfDisplacementAmount);
            }
        }
    }
    
    private static void HandleGeneralConvexShape(CustomBoundsCollider2D collider1, CustomBoundsCollider2D collider2,
        ref HashSet<Vector2> seperatingAxis, ref List<Vector2> axisList)
    {
        float overlapingAmount = 0f;
        AddNormalAxis(collider1, ref seperatingAxis, ref axisList);
        AddNormalAxis(collider2, ref seperatingAxis, ref axisList);
        int overlappingAxis = 0;
        // Debug.Log($"count: {axisList.Count}");
        for (int i = 0; i < axisList.Count; i++)
        {
            Vector2 currentSeparatingAxis = axisList[i];
            // Debug.Log($"currentSeparating axis: {currentSeparatingAxis}");
            collider1.ProjectPointsOntoSeparatingAxis(currentSeparatingAxis, out float min1, out float max1);
            collider2.ProjectPointsOntoSeparatingAxis(currentSeparatingAxis, out float min2, out float max2);
            if (Overlaps(min1, min2, max1, max2, out overlapingAmount))
            {
                Debug.Log($"overlapped on axis: {currentSeparatingAxis}");
                Debug.Log($"collider1 : {collider1.name} mapped Values: {min1}, {max1}");
                Debug.Log($"collider2 : {collider2.name} mapped Values: {min2}, {max2}");
                overlappingAxis++;
            }
        }

        if (overlappingAxis == axisList.Count)
        {
            Debug.Log($"collision!");
            float halfDisplacementAmount = overlapingAmount;
            // CustomBoundsCollider2D.CollisionResponse(collider1, collider2);
            // HandleDisplacingColliders(collider1, collider2, halfDisplacementAmount);
        };
    }

    private static void HandleCircleConvexAxis(IPoints convexShape, CustomBoundsCollider2DCircle circleCollider,
        ref HashSet<Vector2> seperatingAxis, ref List<Vector2> axisList)
    {
        Vector2[] points = convexShape.GetAllConvexPoints(convexShape.Transform.position);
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
        Vector2 axis = difference.normalized;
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
    private static bool Overlaps(float min1, float min2, float max1, float max2, out float amount)
    {
        // holy spaghetti in esscence checks if a range of numbers is inside another range of numbers e.g is the numbers 1-2 inside 1.5 and 3? 
        float localMin1 = MathF.Min(min1, max1);
        float localMin2 = Mathf.Min(min2, max2);
        float localMax1 = Mathf.Max(max1, min1);
        float localMax2 = Mathf.Max(max2, min2);
        // Debug.Log($"Ranges: min 1 - max1 : {min1} - {max1}, min2 - max2 : {min2} - {max2}");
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

    private static bool OverlapsBetter(float min1, float min2, float max1, float max2, out float amount)
    {
        if (max1 < min2 || min1 < max2)
        {
            amount = 0;
            return false;
        }
        
        float overlap = Mathf.Min(max1, max2) - Mathf.Max(min1, min2);
        amount = overlap;
        return true;
    }
    
    
    private static void HandleFlippingMovement(CustomBoundsCollider2D collider1, CustomBoundsCollider2D collider2)
    {
        Vector2 difference2 = (collider2.transform.position - collider1.transform.position);
        Vector2 difference1 = (collider1.transform.position - collider2.transform.position);
        collider1.MovementDirection = difference1;
        collider2.MovementDirection = difference2;
    }

    private static void HandleFlippingMovement(CustomBoundsCollider2D collider1, CustomBoundsCollider2D collider2,
        Vector2 direction)
    {
        collider1.MovementDirection = direction;
        collider2.MovementDirection = -direction;
    }

    private static void HandleDisplacingColliders(CustomBoundsCollider2D collider1, CustomBoundsCollider2D collider2, float halfDisplacementAmount)
    {
        collider1.transform.position += (Vector3)collider1.MovementDirection * ((halfDisplacementAmount + StaticCollisionData.Epsilon) * Mathf.Sign(collider1.SpriteMover.magnitude));
        collider2.transform.position += (Vector3)collider2.MovementDirection * ((halfDisplacementAmount + StaticCollisionData.Epsilon) * Mathf.Sign(collider2.SpriteMover.magnitude));
    }

}
}