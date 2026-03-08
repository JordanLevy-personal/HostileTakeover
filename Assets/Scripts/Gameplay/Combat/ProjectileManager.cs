using System.Collections.Generic;
using HostileTakeover.Definitions;
using HostileTakeover.Gameplay.Pooling;
using UnityEngine;

namespace HostileTakeover.Gameplay.Combat
{
    public sealed class ProjectileManager : MonoBehaviour
    {
        private struct ActiveProjectile
        {
            public ProjectileView View;
            public Vector2 Position;
            public Vector2 Velocity;
            public float RemainingLifetime;
            public float Radius;
            public float Damage;
        }

        private readonly List<ActiveProjectile> _activeProjectiles = new List<ActiveProjectile>();

        private ArenaBounds _arenaBounds;
        private EnemyRegistry _enemyRegistry;
        private ComponentPool<ProjectileView> _projectilePool;
        private Transform _poolRoot;
        private WeaponDefinition _weaponDefinition;

        public void Initialize(WeaponDefinition weaponDefinition, ArenaBounds arenaBounds, EnemyRegistry enemyRegistry)
        {
            _weaponDefinition = weaponDefinition;
            _arenaBounds = arenaBounds;
            _enemyRegistry = enemyRegistry;

            if (_poolRoot == null)
            {
                _poolRoot = new GameObject("Projectile Pool").transform;
                _poolRoot.SetParent(transform, false);
            }

            if (_projectilePool == null)
            {
                _projectilePool = new ComponentPool<ProjectileView>(CreateProjectileView, _poolRoot, _weaponDefinition.ProjectilePoolSize);
            }
        }

        public void Fire(Vector2 origin, Vector2 direction, WeaponDefinition weaponDefinition, float damage)
        {
            if (_projectilePool == null || direction.sqrMagnitude <= Mathf.Epsilon)
            {
                return;
            }

            var projectileView = _projectilePool.Get();
            projectileView.Configure(weaponDefinition);
            projectileView.transform.position = origin;

            _activeProjectiles.Add(new ActiveProjectile
            {
                View = projectileView,
                Position = origin,
                Velocity = direction.normalized * weaponDefinition.ProjectileSpeed,
                RemainingLifetime = weaponDefinition.ProjectileLifetime,
                Radius = weaponDefinition.ProjectileRadius,
                Damage = damage
            });
        }

        private void Update()
        {
            if (_arenaBounds == null || _enemyRegistry == null)
            {
                return;
            }

            for (var i = _activeProjectiles.Count - 1; i >= 0; i--)
            {
                var projectile = _activeProjectiles[i];
                projectile.RemainingLifetime -= Time.deltaTime;
                projectile.Position += projectile.Velocity * Time.deltaTime;
                projectile.View.transform.position = projectile.Position;

                if (projectile.RemainingLifetime <= 0f || _arenaBounds.IsOutside(projectile.Position, 1f))
                {
                    DespawnProjectile(i, projectile.View);
                    continue;
                }

                if (_enemyRegistry.TryGetCollision(projectile.Position, projectile.Radius, out var enemy))
                {
                    enemy.ApplyDamage(projectile.Damage);
                    DespawnProjectile(i, projectile.View);
                    continue;
                }

                _activeProjectiles[i] = projectile;
            }
        }

        private void DespawnProjectile(int index, ProjectileView projectileView)
        {
            _activeProjectiles.RemoveAt(index);
            _projectilePool.Release(projectileView);
        }

        private ProjectileView CreateProjectileView()
        {
            var projectileObject = new GameObject("Projectile");
            projectileObject.transform.SetParent(_poolRoot, false);
            projectileObject.AddComponent<SpriteRenderer>();
            return projectileObject.AddComponent<ProjectileView>();
        }
    }
}
