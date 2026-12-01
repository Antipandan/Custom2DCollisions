using System;
using UnityEngine;

namespace CollisionBenchmark
{
    [Serializable]
    public struct BenchmarkEnded
    {
        [SerializeField] public BenchmarkData[] benchmarkResults;
        [SerializeField] public float averageFPS;
        public BenchmarkEnded(BenchmarkData[] benchmarkResults)
        {
            this.benchmarkResults = benchmarkResults;
            averageFPS = 0f;
            averageFPS = CalculateAverageFPS();
        }

        private float CalculateAverageFPS()
        {
            float total = 0f;
            for (int i = 0; i < benchmarkResults.Length; i++)
            {
                total += benchmarkResults[i].FPSCount;
            }
            return total / benchmarkResults.Length;
        }
    }
}