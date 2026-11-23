using System;
using UnityEngine;

namespace CollisionDetectionAlgorithm
{
    public class Simplex
    {
        private Vector2 _p0;
        private Vector2 _p1;
        private Vector2 _p2;

        public int Count { get; private set; }

        public Vector2[] Points
        {
            get => new []{_p0, _p1, _p2};
        }

        public Vector2 this[int index] => index switch
        {
            0 when Count > 0 => _p0,
            1 when Count > 1 => _p1,
            2 when Count > 2 => _p2,
            _ => throw new ArgumentOutOfRangeException(nameof(index))
        };

        // Append the newest point.
        public void Add(Vector2 point)
        {
            if (Count >= 3)
                throw new InvalidOperationException("A 2D simplex can hold at most 3 points.");

            switch (Count)
            {
                case 0: _p0 = point; break;
                case 1: _p1 = point; break;
                case 2: _p2 = point; break;
            }

            Count++;
        }

        // Keep only the newest point.
        public void KeepNewest()
        {
            if (Count == 0)
                throw new InvalidOperationException("The simplex is empty.");

            Vector2 newest = this[Count - 1];
            _p0 = newest;
            Count = 1;
        }

        // Keep the two newest points, in their original order.
        public void KeepNewestTwo()
        {
            if (Count < 2)
                throw new InvalidOperationException("The simplex has fewer than 2 points.");

            Vector2 secondNewest = this[Count - 2];
            Vector2 newest = this[Count - 1];

            _p0 = secondNewest;
            _p1 = newest;
            Count = 2;
        }

        public void Clear() => Count = 0;
    }
}