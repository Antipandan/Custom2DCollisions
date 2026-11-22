using System;
using UnityEngine;

namespace CollisionDetectionAlgorithm
{
    public struct Simplex
    {
        private readonly Vector2?[] points;
        private int count;
        public Simplex(int size_t = 3)
        {
            points = new Vector2?[size_t];
            count = 0;
        }
        
        // This makes things way more simple
        public int Count
        {
            get => count;
            set => count = Mathf.Max(value, 0);
        }

        public Vector2 this[int index]
        {
            get
            {
                if (index < 0 || index >= count) throw new ArgumentOutOfRangeException(nameof(index));
                return points[index] == null ? Vector2.zero : points[index].Value;  
            }
            set
            {
                if (index < 0 || index >= count) throw new ArgumentOutOfRangeException(nameof(index));
                points[index] = value;
            }
        }
        
        public void RemoveAt(int index)
        {
            if (index < 0 || index >= count) throw new ArgumentOutOfRangeException(nameof(index));
            points[index] = null;
            for (int i = points.Length - 1 - index; i > 0; i--)
            {
                points[i] = points[i + 1];
            }
        }
    }
}