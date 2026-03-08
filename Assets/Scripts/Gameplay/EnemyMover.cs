using HostileTakeover.Config;
using UnityEngine;

namespace HostileTakeover.Gameplay
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(CircleCollider2D))]
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class EnemyMover : MonoBehaviour
    {
        private Rigidbody2D enemyRigidbody;
        private CircleCollider2D enemyCollider;
        private SpriteRenderer spriteRenderer;
        private Transform target;
        private float moveSpeed = 3f;

        public void Initialize(EnemyConfig config, Transform movementTarget)
        {
            moveSpeed = config.moveSpeed;
            target = movementTarget;

            enemyRigidbody = GetComponent<Rigidbody2D>();
            enemyCollider = GetComponent<CircleCollider2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();

            enemyRigidbody.bodyType = RigidbodyType2D.Kinematic;
            enemyRigidbody.gravityScale = 0f;
            enemyRigidbody.interpolation = RigidbodyInterpolation2D.Interpolate;
            enemyRigidbody.constraints = RigidbodyConstraints2D.FreezeRotation;

            enemyCollider.isTrigger = true;
            enemyCollider.radius = config.radius;

            spriteRenderer.sprite = RuntimeSpriteFactory.WhiteSquareSprite;
            spriteRenderer.color = config.color;
            spriteRenderer.sortingOrder = 10;

            transform.localScale = Vector3.one * (config.radius * 2f);
        }

        private void FixedUpdate()
        {
            if (enemyRigidbody == null || target == null)
            {
                return;
            }

            var direction = ((Vector2)target.position - enemyRigidbody.position);
            if (direction.sqrMagnitude <= Mathf.Epsilon)
            {
                return;
            }

            var nextPosition = enemyRigidbody.position + (direction.normalized * moveSpeed * Time.fixedDeltaTime);
            enemyRigidbody.MovePosition(nextPosition);
        }
    }
}
