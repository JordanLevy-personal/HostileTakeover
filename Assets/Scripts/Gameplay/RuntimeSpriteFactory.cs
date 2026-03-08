using UnityEngine;

namespace HostileTakeover.Gameplay
{
    public static class RuntimeSpriteFactory
    {
        private static Sprite whiteSquareSprite;

        public static Sprite WhiteSquareSprite
        {
            get
            {
                if (whiteSquareSprite == null)
                {
                    whiteSquareSprite = CreateWhiteSquareSprite();
                }

                return whiteSquareSprite;
            }
        }

        private static Sprite CreateWhiteSquareSprite()
        {
            var texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            texture.name = "RuntimeWhiteSquareTexture";
            texture.filterMode = FilterMode.Point;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.SetPixel(0, 0, Color.white);
            texture.Apply();

            var sprite = Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), Vector2.one * 0.5f, 1f);
            sprite.name = "RuntimeWhiteSquareSprite";
            return sprite;
        }
    }
}
