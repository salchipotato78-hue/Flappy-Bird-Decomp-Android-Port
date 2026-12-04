using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FlappyBird
{
    // Mundo lógico 480x800. Se escala uniformemente (sin estirar) y el espacio
    // sobrante se reparte hacia los lados (o arriba) para que nada quede cortado.
    public static class VirtualView
    {
        public const float BaseWidth = 480f;
        public const float BaseHeight = 800f;

        public static float Scale = 1f;
        public static float OffsetX;
        public static float OffsetY;
        public static float Left = 0f;
        public static float Right = BaseWidth;
        public static float Top = 0f;
        public static float Bottom = BaseHeight;
        public static Matrix Transform = Matrix.Identity;

        public static void Update(int backBufferWidth, int backBufferHeight)
        {
            if (backBufferWidth <= 0 || backBufferHeight <= 0)
            {
                backBufferWidth = (int) BaseWidth;
                backBufferHeight = (int) BaseHeight;
            }
            Scale = Math.Min(backBufferWidth / BaseWidth, backBufferHeight / BaseHeight);
            OffsetX = (backBufferWidth - BaseWidth * Scale) / 2f;
            OffsetY = backBufferHeight - BaseHeight * Scale; // ancla al borde inferior
            Left = -OffsetX / Scale;
            Right = (backBufferWidth - OffsetX) / Scale;
            Top = -OffsetY / Scale;
            Bottom = BaseHeight;
            Transform = Matrix.CreateScale(Scale) * Matrix.CreateTranslation(OffsetX, OffsetY, 0f);
        }

        public static float ToVirtualX(float screenX) => (screenX - OffsetX) / Scale;
        public static float ToVirtualY(float screenY) => (screenY - OffsetY) / Scale;

        // Repite un sprite para cubrir todo el mundo visible (horizontal y, si hace falta, vertical).
        public static void DrawTiled(Sprite s, SpriteBatch sb, bool vertical)
        {
            Vector2 original = s.Position;
            float w = s.Width;
            float h = s.Height;
            if (w <= 0f || h <= 0f)
            {
                s.Draw(sb);
                return;
            }
            float startX = original.X + (float) Math.Floor((Left - original.X) / w) * w;
            for (float x = startX; x < Right; x += w)
            {
                for (float y = original.Y; y > Top; y -= h)
                {
                    s.Position = new Vector2(x, y);
                    s.Draw(sb);
                    if (!vertical) break;
                }
            }
            s.Position = original;
        }
    }
}
