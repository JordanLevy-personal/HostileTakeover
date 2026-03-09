using HostileTakeover.Definitions;
using HostileTakeover.Gameplay;
using HostileTakeover.Gameplay.Combat;
using HostileTakeover.Gameplay.Economy;
using HostileTakeover.Runtime;
using HostileTakeover.UI;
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
            Time.timeScale = 1f;

            var definitions = GameplayDefinitionsProvider.LoadOrCreateDefaults();
            var capitalWallet = new CapitalWallet();
            var combatRuntime = new PlayerCombatRuntime();
            var enemyRegistry = new EnemyRegistry();
            capitalWallet.CapitalChanged += capital => Debug.Log($"Capital: {capital}");

            var arena = ResolveArena(definitions.Arena);
            ResolveCamera(arena);

            var projectileManager = ResolveProjectileManager(definitions.StarterWeapon, arena, enemyRegistry);
            var capitalDropSpawner = ResolveCapitalDropSpawner(definitions.Capital);
            var player = ResolvePlayer(definitions.Player, definitions.StarterWeapon, arena, enemyRegistry, projectileManager, capitalWallet, combatRuntime);
            var spawner = ResolveSpawner(definitions.Spawner, definitions.Enemy, arena, player.transform, enemyRegistry, capitalDropSpawner);
            var runLoopDriver = ResolveRunLoopDriver(spawner);
            ResolveRunHudPresenter(capitalWallet, runLoopDriver.Controller);
        }

        private ArenaBounds ResolveArena(ArenaDefinition definition)
        {
            var arena = Object.FindFirstObjectByType<ArenaBounds>();
            if (arena == null)
            {
                var arenaObject = new GameObject("Arena");
                arenaObject.transform.SetParent(transform, false);
                arena = arenaObject.AddComponent<ArenaBounds>();
            }

            arena.Initialize(definition);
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

        private PlayerMover ResolvePlayer(
            PlayerDefinition playerDefinition,
            WeaponDefinition weaponDefinition,
            ArenaBounds arena,
            EnemyRegistry enemyRegistry,
            ProjectileManager projectileManager,
            CapitalWallet capitalWallet,
            PlayerCombatRuntime combatRuntime)
        {
            var player = Object.FindFirstObjectByType<PlayerMover>();
            if (player == null)
            {
                var playerObject = new GameObject("Player");
                playerObject.transform.SetParent(transform, false);
                playerObject.AddComponent<SpriteRenderer>();
                playerObject.AddComponent<CircleCollider2D>();
                playerObject.AddComponent<Rigidbody2D>();
                playerObject.AddComponent<PlayerCollector>();
                playerObject.AddComponent<PlayerShooter>();
                player = playerObject.AddComponent<PlayerMover>();
            }

            player.transform.position = Vector3.zero;

            player.Initialize(playerDefinition, arena);
            player.GetComponent<PlayerCollector>().Initialize(capitalWallet);
            player.GetComponent<PlayerShooter>().Initialize(weaponDefinition, enemyRegistry, projectileManager, combatRuntime);
            return player;
        }

        private EnemySpawner ResolveSpawner(
            SpawnerDefinition spawnerDefinition,
            EnemyDefinition enemyDefinition,
            ArenaBounds arena,
            Transform playerTransform,
            EnemyRegistry enemyRegistry,
            CapitalDropSpawner capitalDropSpawner)
        {
            var spawner = Object.FindFirstObjectByType<EnemySpawner>();
            if (spawner == null)
            {
                var spawnerObject = new GameObject("Enemy Spawner");
                spawnerObject.transform.SetParent(transform, false);
                spawner = spawnerObject.AddComponent<EnemySpawner>();
            }

            spawner.Initialize(spawnerDefinition, enemyDefinition, arena, playerTransform, enemyRegistry, capitalDropSpawner);
            return spawner;
        }

        private ProjectileManager ResolveProjectileManager(WeaponDefinition weaponDefinition, ArenaBounds arena, EnemyRegistry enemyRegistry)
        {
            var projectileManager = Object.FindFirstObjectByType<ProjectileManager>();
            if (projectileManager == null)
            {
                var projectileManagerObject = new GameObject("Projectile Manager");
                projectileManagerObject.transform.SetParent(transform, false);
                projectileManager = projectileManagerObject.AddComponent<ProjectileManager>();
            }

            projectileManager.Initialize(weaponDefinition, arena, enemyRegistry);
            return projectileManager;
        }

        private CapitalDropSpawner ResolveCapitalDropSpawner(CapitalDefinition capitalDefinition)
        {
            var capitalDropSpawner = Object.FindFirstObjectByType<CapitalDropSpawner>();
            if (capitalDropSpawner == null)
            {
                var capitalDropSpawnerObject = new GameObject("Capital Drop Spawner");
                capitalDropSpawnerObject.transform.SetParent(transform, false);
                capitalDropSpawner = capitalDropSpawnerObject.AddComponent<CapitalDropSpawner>();
            }

            capitalDropSpawner.Initialize(capitalDefinition);
            return capitalDropSpawner;
        }

        private RunLoopDriver ResolveRunLoopDriver(EnemySpawner enemySpawner)
        {
            var runLoopDriver = Object.FindFirstObjectByType<RunLoopDriver>();
            if (runLoopDriver == null)
            {
                var driverObject = new GameObject("Run Loop Driver");
                driverObject.transform.SetParent(transform, false);
                runLoopDriver = driverObject.AddComponent<RunLoopDriver>();
            }

            runLoopDriver.Initialize(enemySpawner, 60f);
            return runLoopDriver;
        }

        private RunHudPresenter ResolveRunHudPresenter(CapitalWallet capitalWallet, RunStateController runStateController)
        {
            var runHudPresenter = Object.FindFirstObjectByType<RunHudPresenter>();
            if (runHudPresenter == null)
            {
                var presenterObject = new GameObject("Run HUD");
                runHudPresenter = presenterObject.AddComponent<RunHudPresenter>();
            }

            runHudPresenter.Initialize(capitalWallet, runStateController);
            return runHudPresenter;
        }

        private static Color ScaleColor(Color color, float multiplier)
        {
            return new Color(color.r * multiplier, color.g * multiplier, color.b * multiplier, 1f);
        }
    }
}
