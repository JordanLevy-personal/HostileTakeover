using System;
using UnityEngine;

namespace HostileTakeover.Runtime
{
    public sealed class WaveRuntime
    {
        public event Action<int> WaveChanged;
        public event Action<float> RemainingTimeChanged;

        public WaveRuntime(float waveDuration)
        {
            WaveDuration = Mathf.Max(1f, waveDuration);
        }

        public int CurrentWave { get; private set; }
        public float RemainingTime { get; private set; }
        public float WaveDuration { get; }

        public void StartFirstWave()
        {
            StartWave(1);
        }

        public void StartNextWave()
        {
            StartWave(CurrentWave + 1);
        }

        public bool Tick(float deltaTime)
        {
            if (CurrentWave <= 0 || RemainingTime <= 0f || deltaTime <= 0f)
            {
                return false;
            }

            var nextTime = Mathf.Max(0f, RemainingTime - deltaTime);
            if (Mathf.Approximately(nextTime, RemainingTime))
            {
                return false;
            }

            RemainingTime = nextTime;
            RemainingTimeChanged?.Invoke(RemainingTime);
            return RemainingTime <= 0f;
        }

        private void StartWave(int waveNumber)
        {
            CurrentWave = Mathf.Max(1, waveNumber);
            RemainingTime = WaveDuration;
            WaveChanged?.Invoke(CurrentWave);
            RemainingTimeChanged?.Invoke(RemainingTime);
        }
    }
}
