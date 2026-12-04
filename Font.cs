// Decompiled with JetBrains decompiler
// Type: FlappyBird.Font
// Assembly: FlappyBird, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D5EDC556-1971-420F-9EEF-42EFB211B7FE
// Assembly location: C:\Users\zakga\Desktop\FB\FlappyBird.dll

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FlappyBird
{

    public class Font : Drawable
    {
      private Font.eAlignment _alignment;
      private SpriteFont _spriteFont;
      private string _text;

      public string Text
      {
        get => this._text;
        set => this._text = value;
      }

      public Font(Font.eAlignment alignement, SpriteFont spriteFont)
      {
        this._alignment = alignement;
        this._spriteFont = spriteFont;
      }

      public override void Draw(SpriteBatch spriteBatch)
      {
        Vector2 vector2 = this._spriteFont.MeasureString(this.Text);
        int backBufferWidth = (int) VirtualView.Right;
        double scale = (double) this.Scale;
        if (this._alignment == Font.eAlignment.LEFT)
          spriteBatch.DrawString(this._spriteFont, this.Text, this.Position, this.Color, 0.0f, new Vector2(0.0f, vector2.Y / 2f), this.Scale, SpriteEffects.None, 0.0f);
        else if (this._alignment == Font.eAlignment.CENTER)
        {
          spriteBatch.DrawString(this._spriteFont, this.Text, this.Position, Color.Black, 0.0f, new Vector2((float) ((double) vector2.X / 2.0 + 3.0), vector2.Y / 2f), this.Scale, SpriteEffects.None, 0.0f);
          spriteBatch.DrawString(this._spriteFont, this.Text, this.Position, Color.Black, 0.0f, new Vector2((float) ((double) vector2.X / 2.0 - 3.0), vector2.Y / 2f), this.Scale, SpriteEffects.None, 0.0f);
          spriteBatch.DrawString(this._spriteFont, this.Text, this.Position, Color.Black, 0.0f, new Vector2(vector2.X / 2f, (float) ((double) vector2.Y / 2.0 + 3.0)), this.Scale, SpriteEffects.None, 0.0f);
          spriteBatch.DrawString(this._spriteFont, this.Text, this.Position, Color.Black, 0.0f, new Vector2(vector2.X / 2f, (float) ((double) vector2.Y / 2.0 - 3.0)), this.Scale, SpriteEffects.None, 0.0f);
          spriteBatch.DrawString(this._spriteFont, this.Text, this.Position, Color.Black, 0.0f, new Vector2((float) ((double) vector2.X / 2.0 + 3.0), (float) ((double) vector2.Y / 2.0 + 3.0)), this.Scale, SpriteEffects.None, 0.0f);
          spriteBatch.DrawString(this._spriteFont, this.Text, this.Position, Color.Black, 0.0f, new Vector2((float) ((double) vector2.X / 2.0 - 3.0), (float) ((double) vector2.Y / 2.0 + 3.0)), this.Scale, SpriteEffects.None, 0.0f);
          spriteBatch.DrawString(this._spriteFont, this.Text, this.Position, Color.Black, 0.0f, new Vector2((float) ((double) vector2.X / 2.0 - 3.0), (float) ((double) vector2.Y / 2.0 - 3.0)), this.Scale, SpriteEffects.None, 0.0f);
          spriteBatch.DrawString(this._spriteFont, this.Text, this.Position, Color.Black, 0.0f, new Vector2((float) ((double) vector2.X / 2.0 + 3.0), (float) ((double) vector2.Y / 2.0 - 3.0)), this.Scale, SpriteEffects.None, 0.0f);
          spriteBatch.DrawString(this._spriteFont, this.Text, this.Position, Color.Black, 0.0f, new Vector2((float) ((double) vector2.X / 2.0 - 5.0), (float) ((double) vector2.Y / 2.0 - 5.0)), this.Scale * 1.1f, SpriteEffects.None, 0.0f);
          spriteBatch.DrawString(this._spriteFont, this.Text, this.Position, this.Color, 0.0f, new Vector2(vector2.X / 2f, vector2.Y / 2f), this.Scale, SpriteEffects.None, 0.0f);
        }
        else
        {
          if (this._alignment != Font.eAlignment.RIGHT)
            return;
          spriteBatch.DrawString(this._spriteFont, this.Text, this.Position, Color.Black, 0.0f, new Vector2(vector2.X + 3f, vector2.Y / 2f), this.Scale, SpriteEffects.None, 0.0f);
          spriteBatch.DrawString(this._spriteFont, this.Text, this.Position, Color.Black, 0.0f, new Vector2(vector2.X - 3f, vector2.Y / 2f), this.Scale, SpriteEffects.None, 0.0f);
          spriteBatch.DrawString(this._spriteFont, this.Text, this.Position, Color.Black, 0.0f, new Vector2(vector2.X, (float) ((double) vector2.Y / 2.0 + 3.0)), this.Scale, SpriteEffects.None, 0.0f);
          spriteBatch.DrawString(this._spriteFont, this.Text, this.Position, Color.Black, 0.0f, new Vector2(vector2.X, (float) ((double) vector2.Y / 2.0 - 3.0)), this.Scale, SpriteEffects.None, 0.0f);
          spriteBatch.DrawString(this._spriteFont, this.Text, this.Position, Color.Black, 0.0f, new Vector2(vector2.X + 3f, (float) ((double) vector2.Y / 2.0 + 3.0)), this.Scale, SpriteEffects.None, 0.0f);
          spriteBatch.DrawString(this._spriteFont, this.Text, this.Position, Color.Black, 0.0f, new Vector2(vector2.X - 3f, (float) ((double) vector2.Y / 2.0 + 3.0)), this.Scale, SpriteEffects.None, 0.0f);
          spriteBatch.DrawString(this._spriteFont, this.Text, this.Position, Color.Black, 0.0f, new Vector2(vector2.X - 3f, (float) ((double) vector2.Y / 2.0 - 3.0)), this.Scale, SpriteEffects.None, 0.0f);
          spriteBatch.DrawString(this._spriteFont, this.Text, this.Position, Color.Black, 0.0f, new Vector2(vector2.X + 3f, (float) ((double) vector2.Y / 2.0 - 3.0)), this.Scale, SpriteEffects.None, 0.0f);
          spriteBatch.DrawString(this._spriteFont, this.Text, this.Position, this.Color, 0.0f, new Vector2(vector2.X, vector2.Y / 2f), this.Scale, SpriteEffects.None, 0.0f);
        }
      }

      public enum eAlignment
      {
        LEFT,
        CENTER,
        RIGHT,
      }
    }
}
