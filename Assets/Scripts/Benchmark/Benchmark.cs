using System.Collections.Generic;
using CustomUtility;
using UnityEngine;

namespace CollisionBenchmark
{
    [System.Serializable]
    public class Benchmark : CustomMonobehaviour
    {
        [SerializeField] [HideInInspector] private List<BenchmarkData> benchmarkData = new List<BenchmarkData>(Constants.preAllocatedColliders);
        [SerializeField] private FPS FpsCounter;
        private EventBinding<BenchmarkEnded> OnBenchmarkEnded;

        protected override void Awake()
        {
            base.Awake();
            OnBenchmarkEnded = new EventBinding<BenchmarkEnded>(WriteToJSOnFile);
        }

        protected override void CheckReferences()
        {
            ReferenceValidator.CheckComponentForNull(ref FpsCounter, out bool FPSNull, gameObject, nameof(FpsCounter), preventPlay: false);
            if (FPSNull)
            {
                ErrorHandling.PreventEnteringPlayMode($"Unable to enter play mode because the component:" +
                                                      $" {nameof(FPS)} isn't attached to any script. This component is" +
                                                      $" vital for the application to work properly!");
            }
        }

        protected override void SubscribeEvents()
        {
            base.SubscribeEvents();
            EventBus<BenchmarkEnded>.Register(OnBenchmarkEnded);
        }

        protected override void UnsubscribeEvents()
        {
            EventBus<BenchmarkEnded>.DeRegister(OnBenchmarkEnded);   
        }

        private void WriteToJSOnFile(BenchmarkEnded results)
        {
            
        }
    }
}