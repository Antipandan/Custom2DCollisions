using System.Collections.Generic;
using CustomUtility;
using UnityEngine;

namespace CollisionBenchmark
{
    [System.Serializable]
    public class Benchmark : CustomMonobehaviour
    {
        [SerializeField] private List<BenchmarkData> benchmarkData;
        [SerializeField] private FPS FpsCounter;

        protected override void SubscribeEvents()
        {
            base.SubscribeEvents();
        }

        protected override void UnsubscribeEvents()
        {
            
        }
    }
}