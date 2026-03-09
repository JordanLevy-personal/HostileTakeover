using HostileTakeover.Runtime;
using NUnit.Framework;

namespace HostileTakeover.Tests.EditMode
{
    public sealed class RunStateControllerTests
    {
        [Test]
        public void StartRun_EntersFirstWavePlayingState()
        {
            var actions = new FakeRunLoopActions();
            var controller = new RunStateController(new WaveRuntime(60f), actions);

            controller.StartRun();

            Assert.That(controller.CurrentState, Is.EqualTo(RunState.WavePlaying));
            Assert.That(controller.CurrentWave, Is.EqualTo(1));
            Assert.That(controller.RemainingWaveTime, Is.EqualTo(60f));
            Assert.That(actions.LastSpawningEnabled, Is.True);
        }

        [Test]
        public void Tick_WhenWaveExpires_TransitionsToShop()
        {
            var actions = new FakeRunLoopActions();
            var controller = new RunStateController(new WaveRuntime(60f), actions);
            controller.StartRun();

            controller.Tick(60f);

            Assert.That(controller.CurrentState, Is.EqualTo(RunState.Shop));
            Assert.That(actions.SpawningDisableCalls, Is.EqualTo(1));
            Assert.That(actions.DespawnCalls, Is.EqualTo(1));
            Assert.That(actions.LastAwardDrops, Is.False);
        }

        [Test]
        public void StartNextWave_FromShop_IncrementsWaveAndResetsTimer()
        {
            var actions = new FakeRunLoopActions();
            var controller = new RunStateController(new WaveRuntime(60f), actions);
            controller.StartRun();
            controller.Tick(60f);

            controller.StartNextWave();

            Assert.That(controller.CurrentState, Is.EqualTo(RunState.WavePlaying));
            Assert.That(controller.CurrentWave, Is.EqualTo(2));
            Assert.That(controller.RemainingWaveTime, Is.EqualTo(60f));
            Assert.That(actions.LastSpawningEnabled, Is.True);
        }

        [Test]
        public void ShopState_HoldsUntilNextWaveIsRequested()
        {
            var actions = new FakeRunLoopActions();
            var controller = new RunStateController(new WaveRuntime(60f), actions);
            controller.StartRun();
            controller.Tick(60f);

            controller.Tick(10f);

            Assert.That(controller.CurrentState, Is.EqualTo(RunState.Shop));
            Assert.That(controller.CurrentWave, Is.EqualTo(1));
            Assert.That(actions.DespawnCalls, Is.EqualTo(1));
        }

        private sealed class FakeRunLoopActions : IRunLoopActions
        {
            public bool LastAwardDrops { get; private set; }
            public bool LastSpawningEnabled { get; private set; }
            public int DespawnCalls { get; private set; }
            public int SpawningDisableCalls { get; private set; }

            public void SetSpawningEnabled(bool isEnabled)
            {
                LastSpawningEnabled = isEnabled;

                if (!isEnabled)
                {
                    SpawningDisableCalls++;
                }
            }

            public void DespawnAllActive(bool awardDrops)
            {
                LastAwardDrops = awardDrops;
                DespawnCalls++;
            }
        }
    }
}
