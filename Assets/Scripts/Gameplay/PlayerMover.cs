using HostileTakeover.Config;
using UnityEngine;

namespace HostileTakeover.Gameplay
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(CircleCollider2D))]
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class PlayerMover : MonoBehaviour
    {
        private Rigidbody2D playerRigidbody;
        private CircleCollider2D playerCollider;
        private SpriteRenderer spriteRenderer;
        private ArenaBounds arenaBounds;
        private Vector2 movementInput;
        private float moveSpeed = 7f;
        private float radius = 0.35f;

        public float Radius => radius;

        public void Initialize(PlayerConfig config, ArenaBounds arena)
        {
            moveSpeed = config.moveSpeed;
            radius = config.radius;
            arenaBounds = arena;

            playerRigidbody = GetComponent<Rigidbody2D>();
            playerCollider = GetComponent<CircleCollider2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();

            playerRigidbody.gravityScale = 0f;
            playerRigidbody.constraints = RigidbodyConstraints2D.FreezeRotation;
            playerRigidbody.interpolation = RigidbodyInterpolation2D.Interpolate;

            playerCollider.isTrigger = true;
            playerCollider.radius = radius;

            spriteRenderer.sprite = RuntimeSpriteFactory.WhiteSquareSprite;
            spriteRenderer.color = config.color;
            spriteRenderer.sortingOrder = 20;

            transform.localScale = Vector3.one * (radius * 2f);
        }

        private void Update()
        {
            var horizontal = Input.GetAxisRaw("Horizontal");
            var vertical = Input.GetAxisRaw("Vertical");
            movementInput = new Vector2(horizontal, vertical);

            if (movementInput.sqrMagnitude > 1f)
            {
                movementInput = movementInput.normalized;
            }
        }

        private void FixedUpdate()
        {
            if (playerRigidbody == null || arenaBounds == null)
            {
                return;
            }

            var nextPosition = playerRigidbody.position + (movementInput * moveSpeed * Time.fixedDeltaTime);
            playerRigidbody.MovePosition(arenaBounds.ClampInside(nextPosition, radius));
        }
    }
}
