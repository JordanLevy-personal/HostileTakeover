using System;

namespace HostileTakeover.Runtime
{
    public sealed class RunStateController
    {
        private readonly IRunLoopActions _runLoopActions;
        private readonly WaveRuntime _waveRuntime;

        public RunStateController(WaveRuntime waveRuntime, IRunLoopActions runLoopActions)
        {
            _waveRuntime = waveRuntime ?? throw new ArgumentNullException(nameof(waveRuntime));
            _runLoopActions = runLoopActions ?? throw new ArgumentNullException(nameof(runLoopActions));

            _waveRuntime.WaveChanged += wave => WaveChanged?.Invoke(wave);
            _waveRuntime.RemainingTimeChanged += time => RemainingTimeChanged?.Invoke(time);
        }

        public event Action<RunState> StateChanged;
        public event Action<int> WaveChanged;
        public event Action<float> RemainingTimeChanged;

        public RunState CurrentState { get; private set; } = RunState.Boot;
        public int CurrentWave => _waveRuntime.CurrentWave;
        public float RemainingWaveTime => _waveRuntime.RemainingTime;
        public float WaveDuration => _waveRuntime.WaveDuration;

        public void StartRun()
        {
            if (CurrentState != RunState.Boot)
            {
                return;
            }

            _waveRuntime.StartFirstWave();
            _runLoopActions.SetSpawningEnabled(true);
            SetState(RunState.WavePlaying);
        }

        public void Tick(float deltaTime)
        {
            if (CurrentState != RunState.WavePlaying)
            {
                return;
            }

            if (_waveRuntime.Tick(deltaTime))
            {
                EndCurrentWave();
            }
        }

        public void StartNextWave()
        {
            if (CurrentState != RunState.Shop)
            {
                return;
            }

            _waveRuntime.StartNextWave();
            _runLoopActions.SetSpawningEnabled(true);
            SetState(RunState.WavePlaying);
        }

        private void EndCurrentWave()
        {
            SetState(RunState.WaveCleanup);
            _runLoopActions.SetSpawningEnabled(false);
            _runLoopActions.DespawnAllActive(false);
            SetState(RunState.Shop);
        }

        private void SetState(RunState nextState)
        {
            if (CurrentState == nextState)
            {
                return;
            }

            CurrentState = nextState;
            StateChanged?.Invoke(CurrentState);
        }
    }
}
