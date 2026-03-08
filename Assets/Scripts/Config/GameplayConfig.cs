using System;
using UnityEngine;

namespace HostileTakeover.Config
{
    [Serializable]
    public sealed class GameplayConfig
    {
        public ArenaConfig arena = ArenaConfig.CreateDefault();
        public PlayerConfig player = PlayerConfig.CreateDefault();
        public EnemyConfig enemy = EnemyConfig.CreateDefault();
        public SpawnerConfig spawner = SpawnerConfig.CreateDefault();

        public static GameplayConfig CreateDefault()
        {
            return new GameplayConfig();
        }

        public void Sanitize()
        {
            if (arena == null)
            {
                arena = ArenaConfig.CreateDefault();
            }

            if (player == null)
            {
                player = PlayerConfig.CreateDefault();
            }

            if (enemy == null)
            {
                enemy = EnemyConfig.CreateDefault();
            }

            if (spawner == null)
            {
                spawner = SpawnerConfig.CreateDefault();
            }

            arena.Sanitize();
            player.Sanitize();
            enemy.Sanitize();
            spawner.Sanitize();
        }
    }

    [Serializable]
    public sealed class ArenaConfig
    {
        public Vector2 halfSize = new Vector2(9f, 5f);
        public float borderThickness = 0.2f;
        public Color backgroundColor = new Color(0.07f, 0.08f, 0.12f, 1f);
        public Color boundaryColor = new Color(0.19f, 0.24f, 0.32f, 1f);

        public static ArenaConfig CreateDefault()
        {
            return new ArenaConfig();
        }

        public void Sanitize()
        {
            halfSize.x = Mathf.Max(4f, halfSize.x);
            halfSize.y = Mathf.Max(3f, halfSize.y);
            borderThickness = Mathf.Max(0.05f, borderThickness);
        }
    }

    [Serializable]
    public sealed class PlayerConfig
    {
        public float moveSpeed = 7f;
        public float radius = 0.35f;
        public Color color = new Color(0.37f, 0.9f, 0.78f, 1f);

        public static PlayerConfig CreateDefault()
        {
            return new PlayerConfig();
        }

        public void Sanitize()
        {
            moveSpeed = Mathf.Max(0.1f, moveSpeed);
            radius = Mathf.Max(0.1f, radius);
        }
    }

    [Serializable]
    public sealed class EnemyConfig
    {
        public float moveSpeed = 3.1f;
        public float radius = 0.33f;
        public Color color = new Color(0.95f, 0.42f, 0.45f, 1f);

        public static EnemyConfig CreateDefault()
        {
            return new EnemyConfig();
        }

        public void Sanitize()
        {
            moveSpeed = Mathf.Max(0.1f, moveSpeed);
            radius = Mathf.Max(0.1f, radius);
        }
    }

    [Serializable]
    public sealed class SpawnerConfig
    {
        public float spawnInterval = 0.8f;
        public float spawnOffset = 1.25f;

        public static SpawnerConfig CreateDefault()
        {
            return new SpawnerConfig();
        }

        public void Sanitize()
        {
            spawnInterval = Mathf.Max(0.05f, spawnInterval);
            spawnOffset = Mathf.Max(0.1f, spawnOffset);
        }
    }
}
