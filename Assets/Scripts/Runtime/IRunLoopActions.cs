namespace HostileTakeover.Runtime
{
    public interface IRunLoopActions
    {
        void SetSpawningEnabled(bool isEnabled);
        void DespawnAllActive(bool awardDrops);
    }
}
