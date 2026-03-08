using HostileTakeover.Definitions;
using HostileTakeover.Gameplay;
using UnityEngine;

namespace HostileTakeover.Gameplay.Combat
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class ProjectileView : MonoBehaviour
    {
        private SpriteRenderer _spriteRenderer;

        public void Configure(WeaponDefinition weaponDefinition)
        {
            if (_spriteRenderer == null)
            {
                _spriteRenderer = GetComponent<SpriteRenderer>();
            }

            _spriteRenderer.sprite = RuntimeSpriteFactory.WhiteSquareSprite;
            _spriteRenderer.color = weaponDefinition.ProjectileColor;
            _spriteRenderer.sortingOrder = 15;

            transform.localScale = Vector3.one * (weaponDefinition.ProjectileRadius * 2f);
        }
    }
}
