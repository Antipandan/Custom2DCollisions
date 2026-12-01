using System;
using System.Collections.Generic;
using UnityEngine;

namespace CollisionBenchmark
{
    [Serializable]
    internal struct BenchmarkEndNiceFormat
    {
        [SerializeField] [HideInInspector] private BenchmarkDataNiceFormat[] data;
        private string averageFPS;
        internal BenchmarkEndNiceFormat(BenchmarkEnded rawData)
        {
            // nice to work with!
            if (rawData.benchmarkResults == null) throw new ArgumentNullException(nameof(rawData.benchmarkResults));
            List<BenchmarkDataNiceFormat> rawDataNiceFormat = new List<BenchmarkDataNiceFormat>(rawData.benchmarkResults.Length);
            foreach (BenchmarkData raw in rawData.benchmarkResults)
            {
                rawDataNiceFormat.Add(new BenchmarkDataNiceFormat(raw));
            }
            data = rawDataNiceFormat.ToArray();
            averageFPS = rawData.averageFPS.ToString("0.00");
        }
        
        public string AverageFPS
        {
            get => averageFPS;
        }
    }
}