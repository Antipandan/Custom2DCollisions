using System;

namespace CustomUtility
{
    public static class SystemRandomExtensions
    {
        public static double Range(this Random random, float min, float max)
        {
            return random.NextDouble() * (max - min) + min;
        }

        public static float RangeFloat(this Random random, float min, float max)
        {
            return (float) random.NextDouble() * (max - min) + min;
        }
    }
}