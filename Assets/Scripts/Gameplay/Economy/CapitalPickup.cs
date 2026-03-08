using HostileTakeover.Definitions;
using HostileTakeover.Gameplay;
using HostileTakeover.Runtime;
using UnityEngine;

namespace HostileTakeover.Gameplay.Economy
{
    [RequireComponent(typeof(CircleCollider2D))]
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class CapitalPickup : MonoBehaviour
    {
        private CircleCollider2D _pickupCollider;
        private SpriteRenderer _spriteRenderer;
        private System.Action<CapitalPickup> _returnToPool;
        private int _value;

        public void Spawn(CapitalDefinition capitalDefinition, Vector2 position, System.Action<CapitalPickup> returnToPool)
        {
            if (_pickupCollider == null)
            {
                _pickupCollider = GetComponent<CircleCollider2D>();
            }

            if (_spriteRenderer == null)
            {
                _spriteRenderer = GetComponent<SpriteRenderer>();
            }

            _returnToPool = returnToPool;
            _value = capitalDefinition.Value;

            _pickupCollider.isTrigger = true;
            _pickupCollider.radius = capitalDefinition.Radius;

            _spriteRenderer.sprite = RuntimeSpriteFactory.WhiteSquareSprite;
            _spriteRenderer.color = capitalDefinition.Color;
            _spriteRenderer.sortingOrder = 5;

            transform.position = position;
            transform.localScale = Vector3.one * (capitalDefinition.Radius * 2f);
        }

        public void Collect(CapitalWallet wallet)
        {
            if (wallet == null)
            {
                return;
            }

            wallet.Add(_value);
            _returnToPool?.Invoke(this);
        }
    }
}
