using HostileTakeover.Definitions;

namespace HostileTakeover.Runtime
{
    public sealed class PlayerCombatRuntime
    {
        public float DamageMultiplier { get; private set; } = 1f;
        public float FireRateMultiplier { get; private set; } = 1f;

        public float GetDamage(WeaponDefinition weaponDefinition)
        {
            return weaponDefinition.ProjectileDamage * DamageMultiplier;
        }

        public float GetFireInterval(WeaponDefinition weaponDefinition)
        {
            return weaponDefinition.FireInterval / FireRateMultiplier;
        }

        public void IncreaseDamageByPercent(float percent)
        {
            DamageMultiplier *= 1f + percent;
        }

        public void IncreaseFireRateByPercent(float percent)
        {
            FireRateMultiplier *= 1f + percent;
        }
    }
}
