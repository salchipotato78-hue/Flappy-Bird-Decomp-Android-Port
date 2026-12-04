// Decompiled with JetBrains decompiler
// Type: FlappyBird.Extensions
// Assembly: FlappyBird, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D5EDC556-1971-420F-9EEF-42EFB211B7FE
// Assembly location: C:\Users\zakga\Desktop\FB\FlappyBird.dll

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FlappyBird
{

    public static class Extensions
    {
      public static int ToInt(this float f)
      {
        return (double) f > 0.0 ? (int) ((double) f + 0.5) : (int) ((double) f - 0.5);
      }

      public static void DrawStringCentered(
        this SpriteBatch spriteBatch,
        SpriteFont spriteFont,
        string text,
        float y,
        Color color,
        float scale)
      {
        Vector2 vector2 = spriteFont.MeasureString(text);
        float x = (float) (240.0 - (double) vector2.X * (0.5 * (double) scale));
        spriteBatch.DrawString(spriteFont, text, new Vector2(x, y), color, 0.0f, Vector2.Zero, scale, SpriteEffects.None, 0.0f);
      }
    }
}
