using UnityEngine;

public struct MinMaXVector
{
    private Vector2 min;
    private Vector2 max;

    public MinMaXVector(Vector2 min, Vector2 max)
    {
        this.min = min;
        this.max = max;
    }

    public Vector2 Min
    {
        get => min;
    }

    public Vector2 Max
    {
        get => max;
    }

    public MinMaXVector GetMinMaxVector(params Vector2[] vectors)
    {
        float minX = 0f, minY = 0f, maxX = 0f, maxY = 0f;
        for (int i = 0; i < vectors.Length; i++)
        {
            if (minX == 0)
            {
                
            }
        }
    }
}