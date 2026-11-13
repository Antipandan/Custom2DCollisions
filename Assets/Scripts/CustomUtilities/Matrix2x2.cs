using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace CustomUtility
{
    /// <summary>
    /// Row major matrix2x2 read as follows:
    /// <br/>
    /// [ - Row1 - ] being m00, m01 <br/>
    /// [ - Row2 - ] being m10, m11
    /// </summary>
    public struct Matrix2x2
    {
        // row major 
        private float m00, m01;
        private float m10, m11;

        public Matrix2x2(float m00, float m01, float m10, float m11)
        {
            this.m00 = m00; this.m01 = m01;
            this.m10 = m10; this.m11 = m11;
        }

        public static Matrix2x2 Identity()
        {
            return new Matrix2x2(1f, 0f, 0f, 1f);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2 ConstructRotationMatrix(float radians)
        {
            float m00 = Mathf.Cos(radians); float m01 = Mathf.Sin(radians);
            float m10 = -Mathf.Sin(radians); float m11 = Mathf.Cos(radians);
            return new Matrix2x2(m00, m01, m10, m11);
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2 ConstructRotationMatrixDegrees(float degrees)
        {
            float radians = degrees * Mathf.Deg2Rad;
            return ConstructRotationMatrix(radians);
        }

        public static Vector2 operator *(Vector2 left, Matrix2x2 right)
        {
            return new Vector2(
                left.x * right.m00 + left.y * right.m10,
                left.x * right.m01 + left.y * right.m11);
        }

        // https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/indexers/
        public float this[uint column, uint row]
        {
            get
            {
                if (column == 0 && row == 0) return m00;
                if (column == 0 && row == 1) return m01;
                if (column == 1 && row == 0) return m10;
                if (column == 1 && row == 1) return m11;
                throw new ArgumentOutOfRangeException();
            }
            set
            {
                if (column == 0 && row == 0) m00 = value;
                if (column == 0 && row == 1) m01 = value;
                if (column == 1 && row == 0) m10 = value;
                if (column == 1 && row == 1) m11 = value;
                throw new ArgumentOutOfRangeException();
            }
        }
    }
}