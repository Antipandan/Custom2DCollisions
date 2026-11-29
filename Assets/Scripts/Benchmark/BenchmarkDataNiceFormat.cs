using System;
using System.Globalization;
using UnityEngine;

namespace CollisionBenchmark
{
    [Serializable]
    internal struct BenchmarkDataNiceFormat
    {
        [SerializeField] private string FPS;
        [SerializeField] private uint nrColliders;

        internal BenchmarkDataNiceFormat(BenchmarkData data)
        {
            this.FPS = $"{data.FPSCount.ToString("0.00", CultureInfo.CurrentCulture)}";
            this.nrColliders = data.NrColliders;
        }
    }
}