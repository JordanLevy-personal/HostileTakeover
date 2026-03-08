using HostileTakeover.Definitions;
using UnityEngine;

namespace HostileTakeover.Gameplay
{
    public sealed class ArenaBounds : MonoBehaviour
    {
        private const string BackgroundName = "Arena Fill";
        private const string TopBorderName = "Top Border";
        private const string BottomBorderName = "Bottom Border";
        private const string LeftBorderName = "Left Border";
        private const string RightBorderName = "Right Border";

        private Vector2 halfSize = new Vector2(9f, 5f);
        private float borderThickness = 0.2f;
        private Color backgroundColor = new Color(0.07f, 0.08f, 0.12f, 1f);
        private Color boundaryColor = new Color(0.19f, 0.24f, 0.32f, 1f);

        public Vector2 HalfSize => halfSize;
        public Color BackgroundColor => backgroundColor;

        public void Initialize(ArenaDefinition definition)
        {
            halfSize = definition.HalfSize;
            borderThickness = definition.BorderThickness;
            backgroundColor = definition.BackgroundColor;
            boundaryColor = definition.BoundaryColor;

            ConfigureVisual(BackgroundName, Vector2.zero, halfSize * 2f, backgroundColor, -10);
            ConfigureVisual(TopBorderName, new Vector2(0f, halfSize.y), new Vector2((halfSize.x * 2f) + borderThickness, borderThickness), boundaryColor, -5);
            ConfigureVisual(BottomBorderName, new Vector2(0f, -halfSize.y), new Vector2((halfSize.x * 2f) + borderThickness, borderThickness), boundaryColor, -5);
            ConfigureVisual(LeftBorderName, new Vector2(-halfSize.x, 0f), new Vector2(borderThickness, (halfSize.y * 2f) + borderThickness), boundaryColor, -5);
            ConfigureVisual(RightBorderName, new Vector2(halfSize.x, 0f), new Vector2(borderThickness, (halfSize.y * 2f) + borderThickness), boundaryColor, -5);
        }

        public Vector2 ClampInside(Vector2 position, float padding)
        {
            var clampedX = Mathf.Clamp(position.x, -halfSize.x + padding, halfSize.x - padding);
            var clampedY = Mathf.Clamp(position.y, -halfSize.y + padding, halfSize.y - padding);
            return new Vector2(clampedX, clampedY);
        }

        public Vector2 GetRandomSpawnPosition(float spawnOffset)
        {
            var side = Random.Range(0, 4);
            var horizontal = Random.Range(-halfSize.x, halfSize.x);
            var vertical = Random.Range(-halfSize.y, halfSize.y);

            switch (side)
            {
                case 0:
                    return new Vector2(horizontal, halfSize.y + spawnOffset);
                case 1:
                    return new Vector2(horizontal, -halfSize.y - spawnOffset);
                case 2:
                    return new Vector2(-halfSize.x - spawnOffset, vertical);
                default:
                    return new Vector2(halfSize.x + spawnOffset, vertical);
            }
        }

        public bool IsOutside(Vector2 position, float padding)
        {
            return position.x < -halfSize.x - padding
                || position.x > halfSize.x + padding
                || position.y < -halfSize.y - padding
                || position.y > halfSize.y + padding;
        }

        private void ConfigureVisual(string childName, Vector2 localPosition, Vector2 size, Color color, int sortingOrder)
        {
            var child = transform.Find(childName);
            if (child == null)
            {
                child = new GameObject(childName).transform;
                child.SetParent(transform, false);
            }

            child.localPosition = localPosition;
            child.localScale = new Vector3(size.x, size.y, 1f);

            var spriteRenderer = child.GetComponent<SpriteRenderer>();
            if (spriteRenderer == null)
            {
                spriteRenderer = child.gameObject.AddComponent<SpriteRenderer>();
            }

            spriteRenderer.sprite = RuntimeSpriteFactory.WhiteSquareSprite;
            spriteRenderer.color = color;
            spriteRenderer.sortingOrder = sortingOrder;
        }
    }
}
