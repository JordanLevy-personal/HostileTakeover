using HostileTakeover.Config;
using HostileTakeover.Gameplay;
using UnityEngine;

namespace HostileTakeover.Bootstrapping
{
    public sealed class GameplayBootstrapper : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureBootstrapper()
        {
            if (Object.FindFirstObjectByType<GameplayBootstrapper>() != null)
            {
                return;
            }

            var bootstrapperObject = new GameObject(nameof(GameplayBootstrapper));
            bootstrapperObject.AddComponent<GameplayBootstrapper>();
        }

        private void Awake()
        {
            var config = GameplayConfigLoader.LoadOrDefault();

            var arena = ResolveArena(config.arena);
            ResolveCamera(arena);

            var player = ResolvePlayer(config.player, arena);
            ResolveSpawner(config.spawner, config.enemy, arena, player.transform);
        }

        private ArenaBounds ResolveArena(ArenaConfig config)
        {
            var arena = Object.FindFirstObjectByType<ArenaBounds>();
            if (arena == null)
            {
                var arenaObject = new GameObject("Arena");
                arenaObject.transform.SetParent(transform, false);
                arena = arenaObject.AddComponent<ArenaBounds>();
            }

            arena.Initialize(config);
            return arena;
        }

        private Camera ResolveCamera(ArenaBounds arena)
        {
            var camera = Camera.main;
            if (camera == null)
            {
                camera = Object.FindFirstObjectByType<Camera>();
            }

            if (camera == null)
            {
                var cameraObject = new GameObject("Main Camera");
                cameraObject.tag = "MainCamera";
                camera = cameraObject.AddComponent<Camera>();
                cameraObject.AddComponent<AudioListener>();
            }

            camera.orthographic = true;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = ScaleColor(arena.BackgroundColor, 0.35f);

            var aspect = camera.aspect > 0f ? camera.aspect : 16f / 9f;
            var halfWidth = arena.HalfSize.x + 1f;
            var halfHeight = arena.HalfSize.y + 1f;
            camera.orthographicSize = Mathf.Max(halfHeight, halfWidth / aspect);
            camera.transform.position = new Vector3(0f, 0f, -10f);

            return camera;
        }

        private PlayerMover ResolvePlayer(PlayerConfig config, ArenaBounds arena)
        {
            var player = Object.FindFirstObjectByType<PlayerMover>();
            if (player == null)
            {
                var playerObject = new GameObject("Player");
                playerObject.transform.SetParent(transform, false);
                playerObject.AddComponent<SpriteRenderer>();
                playerObject.AddComponent<CircleCollider2D>();
                playerObject.AddComponent<Rigidbody2D>();
                player = playerObject.AddComponent<PlayerMover>();
            }

            player.transform.position = Vector3.zero;
            player.Initialize(config, arena);
            return player;
        }

        private EnemySpawner ResolveSpawner(SpawnerConfig spawnerConfig, EnemyConfig enemyConfig, ArenaBounds arena, Transform playerTransform)
        {
            var spawner = Object.FindFirstObjectByType<EnemySpawner>();
            if (spawner == null)
            {
                var spawnerObject = new GameObject("Enemy Spawner");
                spawnerObject.transform.SetParent(transform, false);
                spawner = spawnerObject.AddComponent<EnemySpawner>();
            }

            spawner.Initialize(spawnerConfig, enemyConfig, arena, playerTransform);
            return spawner;
        }

        private static Color ScaleColor(Color color, float multiplier)
        {
            return new Color(color.r * multiplier, color.g * multiplier, color.b * multiplier, 1f);
        }
    }
}
