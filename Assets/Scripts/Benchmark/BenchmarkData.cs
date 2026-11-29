using System;
using UnityEngine;

namespace CollisionBenchmark
{
    [Serializable]
    public struct BenchmarkData
    {
        [SerializeField] [HideInInspector] private float FPS;
        [SerializeField] [HideInInspector] private uint nrColliders;
        
        public float FPSCount
        {
            get => FPS;
        }

        public uint NrColliders
        {
            get => nrColliders;
        }

        public BenchmarkData(float fps, uint nrColliders)
        {
            this.FPS = fps;
            this.nrColliders = nrColliders;
        }

        public BenchmarkData(float fps, int nrColliders)
        {
            this.FPS = fps;
            this.nrColliders = (uint)Math.Max(nrColliders,0);
        }
    }
}