using System;
using UnityEngine;

namespace CollisionBenchmark
{
    [Serializable]
    public struct BenchmarkEnded
    {
        [SerializeField] public BenchmarkData[] benchmarkResults;
        
        public BenchmarkEnded(BenchmarkData[] benchmarkResults)
        {
            this.benchmarkResults = benchmarkResults;
        }
    }
}