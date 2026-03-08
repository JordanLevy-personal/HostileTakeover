using System.Collections.Generic;
using UnityEngine;

namespace HostileTakeover.Gameplay
{
    public sealed class EnemyRegistry
    {
        private readonly List<EnemyActor> _activeEnemies = new List<EnemyActor>();

        public int Count => _activeEnemies.Count;

        public void Register(EnemyActor enemy)
        {
            if (enemy == null || _activeEnemies.Contains(enemy))
            {
                return;
            }

            _activeEnemies.Add(enemy);
        }

        public void Unregister(EnemyActor enemy)
        {
            if (enemy == null)
            {
                return;
            }

            _activeEnemies.Remove(enemy);
        }

        public bool TryGetNearest(Vector2 position, out EnemyActor nearestEnemy)
        {
            nearestEnemy = null;
            var bestDistanceSquared = float.MaxValue;

            for (var i = _activeEnemies.Count - 1; i >= 0; i--)
            {
                var enemy = _activeEnemies[i];
                if (enemy == null || !enemy.IsSpawned)
                {
                    _activeEnemies.RemoveAt(i);
                    continue;
                }

                var distanceSquared = ((enemy.Position - position)).sqrMagnitude;
                if (distanceSquared < bestDistanceSquared)
                {
                    bestDistanceSquared = distanceSquared;
                    nearestEnemy = enemy;
                }
            }

            return nearestEnemy != null;
        }

        public bool TryGetCollision(Vector2 position, float radius, out EnemyActor hitEnemy)
        {
            hitEnemy = null;

            for (var i = _activeEnemies.Count - 1; i >= 0; i--)
            {
                var enemy = _activeEnemies[i];
                if (enemy == null || !enemy.IsSpawned)
                {
                    _activeEnemies.RemoveAt(i);
                    continue;
                }

                var combinedRadius = radius + enemy.Radius;
                if ((enemy.Position - position).sqrMagnitude <= combinedRadius * combinedRadius)
                {
                    hitEnemy = enemy;
                    return true;
                }
            }

            return false;
        }
    }
}
