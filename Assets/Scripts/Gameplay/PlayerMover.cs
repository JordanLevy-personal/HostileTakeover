using HostileTakeover.Definitions;
using UnityEngine;

namespace HostileTakeover.Gameplay
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(CircleCollider2D))]
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class PlayerMover : MonoBehaviour
    {
        private Rigidbody2D _playerRigidbody;
        private CircleCollider2D _playerCollider;
        private SpriteRenderer _spriteRenderer;
        private ArenaBounds _arenaBounds;
        private Vector2 _movementInput;
        private float _moveSpeed = 7f;
        private float _radius = 0.35f;

        public float Radius => _radius;

        public void Initialize(PlayerDefinition definition, ArenaBounds arena)
        {
            _moveSpeed = definition.MoveSpeed;
            _radius = definition.Radius;
            _arenaBounds = arena;

            _playerRigidbody = GetComponent<Rigidbody2D>();
            _playerCollider = GetComponent<CircleCollider2D>();
            _spriteRenderer = GetComponent<SpriteRenderer>();

            _playerRigidbody.bodyType = RigidbodyType2D.Dynamic;
            _playerRigidbody.gravityScale = 0f;
            _playerRigidbody.constraints = RigidbodyConstraints2D.FreezeRotation;
            _playerRigidbody.interpolation = RigidbodyInterpolation2D.Interpolate;

            _playerCollider.isTrigger = true;
            _playerCollider.radius = _radius;

            _spriteRenderer.sprite = RuntimeSpriteFactory.WhiteSquareSprite;
            _spriteRenderer.color = definition.Color;
            _spriteRenderer.sortingOrder = 20;

            transform.localScale = Vector3.one * (_radius * 2f);
        }

        private void Update()
        {
            var horizontal = Input.GetAxisRaw("Horizontal");
            var vertical = Input.GetAxisRaw("Vertical");
            _movementInput = new Vector2(horizontal, vertical);

            if (_movementInput.sqrMagnitude > 1f)
            {
                _movementInput = _movementInput.normalized;
            }
        }

        private void FixedUpdate()
        {
            if (_playerRigidbody == null || _arenaBounds == null)
            {
                return;
            }

            var nextPosition = _playerRigidbody.position + (_movementInput * _moveSpeed * Time.fixedDeltaTime);
            _playerRigidbody.MovePosition(_arenaBounds.ClampInside(nextPosition, _radius));
        }
    }
}
