using HostileTakeover.Runtime;
using UnityEngine;

namespace HostileTakeover.Gameplay
{
    public sealed class RunLoopDriver : MonoBehaviour, IRunLoopActions
    {
        private EnemySpawner _enemySpawner;

        public RunStateController Controller { get; private set; }

        public void Initialize(EnemySpawner enemySpawner, float waveDurationSeconds)
        {
            _enemySpawner = enemySpawner;

            if (Controller != null)
            {
                return;
            }

            Controller = new RunStateController(new WaveRuntime(waveDurationSeconds), this);
            Controller.StateChanged += HandleStateChanged;

            Time.timeScale = 1f;
            Controller.StartRun();
        }

        public void SetSpawningEnabled(bool isEnabled)
        {
            _enemySpawner?.SetSpawningEnabled(isEnabled);
        }

        public void DespawnAllActive(bool awardDrops)
        {
            _enemySpawner?.DespawnAllActive(awardDrops);
        }

        private void Update()
        {
            Controller?.Tick(Time.deltaTime);
        }

        private void OnDestroy()
        {
            if (Controller != null)
            {
                Controller.StateChanged -= HandleStateChanged;
            }

            Time.timeScale = 1f;
        }

        private void HandleStateChanged(RunState runState)
        {
            Time.timeScale = runState == RunState.Shop ? 0f : 1f;
        }
    }
}
