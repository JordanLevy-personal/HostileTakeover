using HostileTakeover.Definitions;
using HostileTakeover.Gameplay.Pooling;
using UnityEngine;

namespace HostileTakeover.Gameplay.Economy
{
    public sealed class CapitalDropSpawner : MonoBehaviour
    {
        private CapitalDefinition _capitalDefinition;
        private ComponentPool<CapitalPickup> _capitalPool;
        private Transform _poolRoot;

        public void Initialize(CapitalDefinition capitalDefinition)
        {
            _capitalDefinition = capitalDefinition;

            if (_poolRoot == null)
            {
                _poolRoot = new GameObject("Capital Pool").transform;
                _poolRoot.SetParent(transform, false);
            }

            if (_capitalPool == null)
            {
                _capitalPool = new ComponentPool<CapitalPickup>(CreatePickup, _poolRoot, _capitalDefinition.PoolSize);
            }
        }

        public void SpawnDrops(Vector2 origin, int count)
        {
            if (_capitalDefinition == null || _capitalPool == null)
            {
                return;
            }

            for (var i = 0; i < count; i++)
            {
                var pickup = _capitalPool.Get();
                var scatterOffset = Random.insideUnitCircle * _capitalDefinition.ScatterRadius;
                pickup.Spawn(_capitalDefinition, origin + scatterOffset, ReleasePickup);
            }
        }

        private void ReleasePickup(CapitalPickup pickup)
        {
            _capitalPool.Release(pickup);
        }

        private CapitalPickup CreatePickup()
        {
            var pickupObject = new GameObject("Capital Pickup");
            pickupObject.transform.SetParent(_poolRoot, false);
            pickupObject.AddComponent<SpriteRenderer>();
            pickupObject.AddComponent<CircleCollider2D>();
            return pickupObject.AddComponent<CapitalPickup>();
        }
    }
}
