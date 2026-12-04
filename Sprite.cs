// Decompiled with JetBrains decompiler
// Type: FlappyBird.Sprite
// Assembly: FlappyBird, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D5EDC556-1971-420F-9EEF-42EFB211B7FE
// Assembly location: C:\Users\zakga\Desktop\FB\FlappyBird.dll

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FlappyBird
{

    public class Sprite : Drawable
    {
      public Rectangle Rectangle;
      public int X;
      public int Y;
      public int W;
      public int H;
      public string Name;

      public float Width => (float) this.W * this.Scale;

      public float Height => (float) this.H * this.Scale;

      public Sprite() => this.Position = Vector2.Zero;

      public override void Draw(SpriteBatch spriteBatch)
      {
        spriteBatch.Draw(Game.Texture, this.Position, new Rectangle?(this.Rectangle), this.Color, this.Rotation, this.Origin, this.Scale, SpriteEffects.None, 0.0f);
      }

      public void Init()
      {
        this.Rectangle = new Rectangle(this.X, this.Y, this.W, this.H);
        this.Origin = new Vector2((float) (this.W / 2), (float) (this.H / 2));
      }

      public void CalculateRectangle()
      {
      }

      public Sprite Clone()
      {
        Sprite sprite = new Sprite();
        sprite.X = this.X;
        sprite.Y = this.Y;
        sprite.W = this.W;
        sprite.H = this.H;
        sprite.Name = this.Name;
        sprite.Origin = this.Origin;
        sprite.Rectangle = this.Rectangle;
        sprite.Position = this.Position;
        sprite.Scale = this.Scale;
        return sprite;
      }

      public override void Update(float delta) => base.Update(delta);
    }
}
