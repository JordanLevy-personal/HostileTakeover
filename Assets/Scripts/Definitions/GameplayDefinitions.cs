using UnityEngine;

namespace HostileTakeover.Definitions
{
    [CreateAssetMenu(menuName = "Hostile Takeover/Definitions/Gameplay Definitions")]
    public sealed class GameplayDefinitions : ScriptableObject
    {
        [SerializeField] private ArenaDefinition _arena;
        [SerializeField] private PlayerDefinition _player;
        [SerializeField] private EnemyDefinition _enemy;
        [SerializeField] private SpawnerDefinition _spawner;
        [SerializeField] private WeaponDefinition _starterWeapon;
        [SerializeField] private CapitalDefinition _capital;

        public ArenaDefinition Arena => _arena;
        public PlayerDefinition Player => _player;
        public EnemyDefinition Enemy => _enemy;
        public SpawnerDefinition Spawner => _spawner;
        public WeaponDefinition StarterWeapon => _starterWeapon;
        public CapitalDefinition Capital => _capital;

        public void ApplyDefaults(
            ArenaDefinition arena,
            PlayerDefinition player,
            EnemyDefinition enemy,
            SpawnerDefinition spawner,
            WeaponDefinition starterWeapon,
            CapitalDefinition capital)
        {
            _arena = arena;
            _player = player;
            _enemy = enemy;
            _spawner = spawner;
            _starterWeapon = starterWeapon;
            _capital = capital;
        }

        public void Sanitize()
        {
            if (_arena == null)
            {
                _arena = GameplayDefinitionDefaults.CreateArena();
            }

            if (_player == null)
            {
                _player = GameplayDefinitionDefaults.CreatePlayer();
            }

            if (_enemy == null)
            {
                _enemy = GameplayDefinitionDefaults.CreateEnemy();
            }

            if (_spawner == null)
            {
                _spawner = GameplayDefinitionDefaults.CreateSpawner();
            }

            if (_starterWeapon == null)
            {
                _starterWeapon = GameplayDefinitionDefaults.CreateStarterWeapon();
            }

            if (_capital == null)
            {
                _capital = GameplayDefinitionDefaults.CreateCapital();
            }

            _arena.Sanitize();
            _player.Sanitize();
            _enemy.Sanitize();
            _spawner.Sanitize();
            _starterWeapon.Sanitize();
            _capital.Sanitize();
        }
    }

    [CreateAssetMenu(menuName = "Hostile Takeover/Definitions/Arena")]
    public sealed class ArenaDefinition : ScriptableObject
    {
        [SerializeField] private Vector2 _halfSize = new Vector2(9f, 5f);
        [SerializeField] private float _borderThickness = 0.2f;
        [SerializeField] private Color _backgroundColor = new Color(0.07f, 0.08f, 0.12f, 1f);
        [SerializeField] private Color _boundaryColor = new Color(0.19f, 0.24f, 0.32f, 1f);

        public Vector2 HalfSize => _halfSize;
        public float BorderThickness => _borderThickness;
        public Color BackgroundColor => _backgroundColor;
        public Color BoundaryColor => _boundaryColor;

        public void Sanitize()
        {
            _halfSize.x = Mathf.Max(4f, _halfSize.x);
            _halfSize.y = Mathf.Max(3f, _halfSize.y);
            _borderThickness = Mathf.Max(0.05f, _borderThickness);
        }
    }

    [CreateAssetMenu(menuName = "Hostile Takeover/Definitions/Player")]
    public sealed class PlayerDefinition : ScriptableObject
    {
        [SerializeField] private float _moveSpeed = 7f;
        [SerializeField] private float _radius = 0.35f;
        [SerializeField] private Color _color = new Color(0.37f, 0.9f, 0.78f, 1f);

        public float MoveSpeed => _moveSpeed;
        public float Radius => _radius;
        public Color Color => _color;

        public void Sanitize()
        {
            _moveSpeed = Mathf.Max(0.1f, _moveSpeed);
            _radius = Mathf.Max(0.1f, _radius);
        }
    }

    [CreateAssetMenu(menuName = "Hostile Takeover/Definitions/Enemy")]
    public sealed class EnemyDefinition : ScriptableObject
    {
        [SerializeField] private float _moveSpeed = 3.1f;
        [SerializeField] private float _radius = 0.33f;
        [SerializeField] private float _maxHealth = 3f;
        [SerializeField] private int _capitalDrops = 1;
        [SerializeField] private Color _color = new Color(0.95f, 0.42f, 0.45f, 1f);

        public float MoveSpeed => _moveSpeed;
        public float Radius => _radius;
        public float MaxHealth => _maxHealth;
        public int CapitalDrops => _capitalDrops;
        public Color Color => _color;

        public void Sanitize()
        {
            _moveSpeed = Mathf.Max(0.1f, _moveSpeed);
            _radius = Mathf.Max(0.1f, _radius);
            _maxHealth = Mathf.Max(1f, _maxHealth);
            _capitalDrops = Mathf.Max(1, _capitalDrops);
        }
    }

    [CreateAssetMenu(menuName = "Hostile Takeover/Definitions/Spawner")]
    public sealed class SpawnerDefinition : ScriptableObject
    {
        [SerializeField] private float _spawnInterval = 0.8f;
        [SerializeField] private float _spawnOffset = 1.25f;
        [SerializeField] private int _enemyPoolSize = 18;

        public float SpawnInterval => _spawnInterval;
        public float SpawnOffset => _spawnOffset;
        public int EnemyPoolSize => _enemyPoolSize;

        public void Sanitize()
        {
            _spawnInterval = Mathf.Max(0.05f, _spawnInterval);
            _spawnOffset = Mathf.Max(0.1f, _spawnOffset);
            _enemyPoolSize = Mathf.Max(1, _enemyPoolSize);
        }
    }

    [CreateAssetMenu(menuName = "Hostile Takeover/Definitions/Weapon")]
    public sealed class WeaponDefinition : ScriptableObject
    {
        [SerializeField] private float _fireInterval = 0.35f;
        [SerializeField] private float _projectileSpeed = 15f;
        [SerializeField] private float _projectileLifetime = 1.4f;
        [SerializeField] private float _projectileRadius = 0.12f;
        [SerializeField] private float _projectileDamage = 1f;
        [SerializeField] private int _projectilePoolSize = 40;
        [SerializeField] private Color _projectileColor = new Color(1f, 0.95f, 0.65f, 1f);

        public float FireInterval => _fireInterval;
        public float ProjectileSpeed => _projectileSpeed;
        public float ProjectileLifetime => _projectileLifetime;
        public float ProjectileRadius => _projectileRadius;
        public float ProjectileDamage => _projectileDamage;
        public int ProjectilePoolSize => _projectilePoolSize;
        public Color ProjectileColor => _projectileColor;

        public void Sanitize()
        {
            _fireInterval = Mathf.Max(0.05f, _fireInterval);
            _projectileSpeed = Mathf.Max(0.5f, _projectileSpeed);
            _projectileLifetime = Mathf.Max(0.1f, _projectileLifetime);
            _projectileRadius = Mathf.Max(0.02f, _projectileRadius);
            _projectileDamage = Mathf.Max(0.1f, _projectileDamage);
            _projectilePoolSize = Mathf.Max(1, _projectilePoolSize);
        }
    }

    [CreateAssetMenu(menuName = "Hostile Takeover/Definitions/Capital")]
    public sealed class CapitalDefinition : ScriptableObject
    {
        [SerializeField] private float _radius = 0.18f;
        [SerializeField] private int _value = 1;
        [SerializeField] private int _poolSize = 24;
        [SerializeField] private float _scatterRadius = 0.4f;
        [SerializeField] private Color _color = new Color(0.98f, 0.88f, 0.3f, 1f);

        public float Radius => _radius;
        public int Value => _value;
        public int PoolSize => _poolSize;
        public float ScatterRadius => _scatterRadius;
        public Color Color => _color;

        public void Sanitize()
        {
            _radius = Mathf.Max(0.05f, _radius);
            _value = Mathf.Max(1, _value);
            _poolSize = Mathf.Max(1, _poolSize);
            _scatterRadius = Mathf.Max(0f, _scatterRadius);
        }
    }
}
