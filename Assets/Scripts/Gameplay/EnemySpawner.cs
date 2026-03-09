using HostileTakeover.Definitions;
using HostileTakeover.Gameplay.Economy;
using HostileTakeover.Gameplay.Pooling;
using System.Collections.Generic;
using UnityEngine;

namespace HostileTakeover.Gameplay
{
    public sealed class EnemySpawner : MonoBehaviour
    {
        private ArenaBounds _arenaBounds;
        private Transform _target;
        private EnemyDefinition _enemyDefinition;
        private SpawnerDefinition _spawnerDefinition;
        private EnemyRegistry _enemyRegistry;
        private CapitalDropSpawner _capitalDropSpawner;
        private ComponentPool<EnemyActor> _enemyPool;
        private readonly List<EnemyActor> _activeEnemies = new List<EnemyActor>();
        private Transform _poolRoot;
        private bool _isSpawningEnabled;
        private float _spawnCooldown;

        public void Initialize(
            SpawnerDefinition spawnerDefinition,
            EnemyDefinition enemyDefinition,
            ArenaBounds arena,
            Transform movementTarget,
            EnemyRegistry enemyRegistry,
            CapitalDropSpawner capitalDropSpawner)
        {
            _arenaBounds = arena;
            _target = movementTarget;
            _enemyDefinition = enemyDefinition;
            _spawnerDefinition = spawnerDefinition;
            _enemyRegistry = enemyRegistry;
            _capitalDropSpawner = capitalDropSpawner;
            _isSpawningEnabled = false;
            _spawnCooldown = 0f;

            if (_poolRoot == null)
            {
                _poolRoot = new GameObject("Enemy Pool").transform;
                _poolRoot.SetParent(transform, false);
            }

            if (_enemyPool == null)
            {
                _enemyPool = new ComponentPool<EnemyActor>(CreateEnemyActor, _poolRoot, _spawnerDefinition.EnemyPoolSize);
            }
        }

        private void Update()
        {
            if (!_isSpawningEnabled || _arenaBounds == null || _target == null || _enemyDefinition == null || _spawnerDefinition == null)
            {
                return;
            }

            _spawnCooldown -= Time.deltaTime;
            if (_spawnCooldown > 0f)
            {
                return;
            }

            SpawnEnemy();
            _spawnCooldown = _spawnerDefinition.SpawnInterval;
        }

        private void SpawnEnemy()
        {
            var enemy = _enemyPool.Get();
            enemy.Spawn(_arenaBounds.GetRandomSpawnPosition(_spawnerDefinition.SpawnOffset + _enemyDefinition.Radius));
            _activeEnemies.Add(enemy);
        }

        public void SetSpawningEnabled(bool isEnabled)
        {
            _isSpawningEnabled = isEnabled;

            if (isEnabled)
            {
                _spawnCooldown = 0f;
            }
        }

        public void DespawnAllActive(bool awardDrops)
        {
            for (var i = _activeEnemies.Count - 1; i >= 0; i--)
            {
                var enemy = _activeEnemies[i];
                if (enemy == null || !enemy.IsSpawned)
                {
                    _activeEnemies.RemoveAt(i);
                    continue;
                }

                enemy.Despawn(awardDrops);
            }
        }

        private EnemyActor CreateEnemyActor()
        {
            var enemyObject = new GameObject("Enemy");
            enemyObject.transform.SetParent(_poolRoot, false);
            enemyObject.AddComponent<SpriteRenderer>();
            enemyObject.AddComponent<CircleCollider2D>();
            enemyObject.AddComponent<Rigidbody2D>();

            var enemyActor = enemyObject.AddComponent<EnemyActor>();
            enemyActor.Configure(_enemyDefinition, _target, _enemyRegistry, _capitalDropSpawner, ReleaseEnemy);
            return enemyActor;
        }

        private void ReleaseEnemy(EnemyActor enemyActor)
        {
            _activeEnemies.Remove(enemyActor);
            _enemyPool.Release(enemyActor);
        }
    }
}
