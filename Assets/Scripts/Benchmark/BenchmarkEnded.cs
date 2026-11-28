using System;

namespace CollisionBenchmark
{
    [Serializable]
    public struct BenchmarkEnded
    {
        public readonly BenchmarkData[] benchmarkResults;
    }
}