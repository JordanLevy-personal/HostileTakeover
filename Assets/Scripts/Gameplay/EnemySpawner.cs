using HostileTakeover.Config;
using UnityEngine;

namespace HostileTakeover.Gameplay
{
    public sealed class EnemySpawner : MonoBehaviour
    {
        private ArenaBounds arenaBounds;
        private Transform target;
        private EnemyConfig enemyConfig;
        private float spawnInterval = 0.8f;
        private float spawnOffset = 1.25f;
        private float spawnCooldown;

        public void Initialize(SpawnerConfig spawner, EnemyConfig enemy, ArenaBounds arena, Transform movementTarget)
        {
            arenaBounds = arena;
            target = movementTarget;
            enemyConfig = enemy;
            spawnInterval = spawner.spawnInterval;
            spawnOffset = spawner.spawnOffset;
            spawnCooldown = 0f;
        }

        private void Update()
        {
            if (arenaBounds == null || target == null || enemyConfig == null)
            {
                return;
            }

            spawnCooldown -= Time.deltaTime;
            if (spawnCooldown > 0f)
            {
                return;
            }

            SpawnEnemy();
            spawnCooldown = spawnInterval;
        }

        private void SpawnEnemy()
        {
            var enemyObject = new GameObject("Enemy");
            enemyObject.transform.SetParent(transform, false);
            enemyObject.transform.position = arenaBounds.GetRandomSpawnPosition(spawnOffset + enemyConfig.radius);

            enemyObject.AddComponent<SpriteRenderer>();
            enemyObject.AddComponent<CircleCollider2D>();
            enemyObject.AddComponent<Rigidbody2D>();

            var mover = enemyObject.AddComponent<EnemyMover>();
            mover.Initialize(enemyConfig, target);
        }
    }
}
