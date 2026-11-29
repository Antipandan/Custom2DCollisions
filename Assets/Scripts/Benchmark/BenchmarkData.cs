using System;

namespace CollisionBenchmark
{
    [Serializable]
    public struct BenchmarkData
    {
        private float FPS;
        private uint nrColliders;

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