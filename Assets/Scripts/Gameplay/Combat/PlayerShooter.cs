using HostileTakeover.Definitions;
using HostileTakeover.Runtime;
using UnityEngine;

namespace HostileTakeover.Gameplay.Combat
{
    public sealed class PlayerShooter : MonoBehaviour
    {
        private WeaponDefinition _weaponDefinition;
        private EnemyRegistry _enemyRegistry;
        private ProjectileManager _projectileManager;
        private PlayerCombatRuntime _combatRuntime;
        private PlayerMover _playerMover;
        private float _cooldownRemaining;

        public void Initialize(
            WeaponDefinition weaponDefinition,
            EnemyRegistry enemyRegistry,
            ProjectileManager projectileManager,
            PlayerCombatRuntime combatRuntime)
        {
            _weaponDefinition = weaponDefinition;
            _enemyRegistry = enemyRegistry;
            _projectileManager = projectileManager;
            _combatRuntime = combatRuntime;
            _playerMover = GetComponent<PlayerMover>();
            _cooldownRemaining = _weaponDefinition.FireInterval;
        }

        private void Update()
        {
            if (_weaponDefinition == null || _enemyRegistry == null || _projectileManager == null || _combatRuntime == null)
            {
                return;
            }

            _cooldownRemaining -= Time.deltaTime;
            if (_cooldownRemaining > 0f)
            {
                return;
            }

            if (!_enemyRegistry.TryGetNearest(transform.position, out var nearestEnemy))
            {
                return;
            }

            var direction = ((Vector2)nearestEnemy.transform.position - (Vector2)transform.position);
            if (direction.sqrMagnitude <= Mathf.Epsilon)
            {
                return;
            }

            direction.Normalize();

            var playerRadius = _playerMover != null ? _playerMover.Radius : 0f;
            var spawnPosition = (Vector2)transform.position + (direction * (playerRadius + _weaponDefinition.ProjectileRadius));
            var damage = _combatRuntime.GetDamage(_weaponDefinition);

            _projectileManager.Fire(spawnPosition, direction, _weaponDefinition, damage);
            _cooldownRemaining = _combatRuntime.GetFireInterval(_weaponDefinition);
        }
    }
}
