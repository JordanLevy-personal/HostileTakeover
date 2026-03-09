using System;
using HostileTakeover.Definitions;
using HostileTakeover.Gameplay.Economy;
using UnityEngine;

namespace HostileTakeover.Gameplay
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(CircleCollider2D))]
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class EnemyActor : MonoBehaviour
    {
        private Rigidbody2D _enemyRigidbody;
        private CircleCollider2D _enemyCollider;
        private SpriteRenderer _spriteRenderer;
        private Transform _target;
        private EnemyDefinition _definition;
        private EnemyRegistry _enemyRegistry;
        private CapitalDropSpawner _capitalDropSpawner;
        private Action<EnemyActor> _returnToPool;
        private float _currentHealth;

        public bool IsSpawned { get; private set; }
        public Vector2 Position => _enemyRigidbody != null ? _enemyRigidbody.position : (Vector2)transform.position;
        public float Radius => _definition != null ? _definition.Radius : 0f;

        public void Configure(
            EnemyDefinition definition,
            Transform target,
            EnemyRegistry enemyRegistry,
            CapitalDropSpawner capitalDropSpawner,
            Action<EnemyActor> returnToPool)
        {
            _definition = definition;
            _target = target;
            _enemyRegistry = enemyRegistry;
            _capitalDropSpawner = capitalDropSpawner;
            _returnToPool = returnToPool;

            _enemyRigidbody = GetComponent<Rigidbody2D>();
            _enemyCollider = GetComponent<CircleCollider2D>();
            _spriteRenderer = GetComponent<SpriteRenderer>();

            _enemyRigidbody.bodyType = RigidbodyType2D.Kinematic;
            _enemyRigidbody.gravityScale = 0f;
            _enemyRigidbody.interpolation = RigidbodyInterpolation2D.Interpolate;
            _enemyRigidbody.constraints = RigidbodyConstraints2D.FreezeRotation;

            _enemyCollider.isTrigger = true;
            _enemyCollider.radius = _definition.Radius;

            _spriteRenderer.sprite = RuntimeSpriteFactory.WhiteSquareSprite;
            _spriteRenderer.color = _definition.Color;
            _spriteRenderer.sortingOrder = 10;

            transform.localScale = Vector3.one * (_definition.Radius * 2f);
        }

        public void Spawn(Vector2 position)
        {
            _currentHealth = _definition.MaxHealth;
            IsSpawned = true;
            _enemyRigidbody.position = position;
            transform.position = position;
            _enemyRegistry.Register(this);
        }

        public void ApplyDamage(float damage)
        {
            if (!IsSpawned)
            {
                return;
            }

            _currentHealth -= damage;
            if (_currentHealth <= 0f)
            {
                Die();
            }
        }

        public void Despawn(bool awardDrops)
        {
            if (!IsSpawned)
            {
                return;
            }

            if (awardDrops)
            {
                _capitalDropSpawner.SpawnDrops(Position, _definition.CapitalDrops);
            }

            ReturnToPool();
        }

        private void FixedUpdate()
        {
            if (!IsSpawned || _enemyRigidbody == null || _target == null)
            {
                return;
            }

            var direction = ((Vector2)_target.position - _enemyRigidbody.position);
            if (direction.sqrMagnitude <= Mathf.Epsilon)
            {
                return;
            }

            var nextPosition = _enemyRigidbody.position + (direction.normalized * _definition.MoveSpeed * Time.fixedDeltaTime);
            _enemyRigidbody.MovePosition(nextPosition);
        }

        private void Die()
        {
            Despawn(true);
        }

        private void ReturnToPool()
        {
            if (!IsSpawned)
            {
                return;
            }

            IsSpawned = false;
            _enemyRegistry.Unregister(this);
            _returnToPool?.Invoke(this);
        }

        private void OnDisable()
        {
            IsSpawned = false;
        }
    }
}
