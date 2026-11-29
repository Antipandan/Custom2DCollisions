using System.Collections.Generic;
using System.IO;
using CustomUtility;
using CustomUtility.Singleton;
using UnityEngine;

namespace CollisionBenchmark
{
    [System.Serializable]
    public class Benchmark : CustomMonobehaviour
    {
        private static Benchmark instance;
        [SerializeField] [HideInInspector] private List<BenchmarkData> benchmarkData = new List<BenchmarkData>(Constants.preAllocatedColliders);
        [SerializeField] private FPS FpsCounter;
        private EventBinding<BenchmarkData> benchmarkDataReceived;

        protected override void Awake()
        {
            base.Awake();
            CheckSingleton();
            benchmarkDataReceived = new EventBinding<BenchmarkData>(WriteToBenchmarkData);
        }

        private void CheckSingleton()
        {
            if (instance == null) instance = this;
            else Destroy(gameObject);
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

        private void WriteToBenchmarkData(BenchmarkData newData)
        {
            benchmarkData.Add(newData);
        }

        protected override void SubscribeEvents()
        {
            base.SubscribeEvents();
            EventBus<BenchmarkData>.Register(benchmarkDataReceived);
        }

        protected override void UnsubscribeEvents()
        {
            EventBus<BenchmarkData>.DeRegister(benchmarkDataReceived);
        }

        private void WriteToJSOnFile()
        {
            string jsonPath = Path.Combine(Application.persistentDataPath,
                $"results_{UI.Instance.CurrentCollisionDetectionMethod.GetType().Name}.json");
            Debug.Log($"path: {jsonPath}");
            PrintData();
            BenchmarkEnded rawData = new BenchmarkEnded(benchmarkData.ToArray());
            string contents = JsonUtility.ToJson(new BenchmarkEndNiceFormat(rawData));
            Debug.Log($"serialized contents: {contents}");
            File.WriteAllText(jsonPath, contents);
            Debug.Log($"created: {jsonPath}");
        }

        private void PrintData()
        {
            foreach (BenchmarkData data in benchmarkData)
            {
                Debug.Log($"fps: {data.FPSCount}, colliders: {data.NrColliders}");
            }
        }

        private void ResetCollections()
        {
            benchmarkData.Clear();
        }

        public static void StopBenchmark()
        {
            EventBus<BenchmarkEnded>.Raise();
            EventBus<ResetBenchmark>.Raise();
            instance.WriteToJSOnFile();
            instance.ResetCollections();
        }
    }
}