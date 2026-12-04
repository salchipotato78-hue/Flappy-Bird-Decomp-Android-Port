// Decompiled with JetBrains decompiler
// Type: FlappyBird.Ground
// Assembly: FlappyBird, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D5EDC556-1971-420F-9EEF-42EFB211B7FE
// Assembly location: C:\Users\zakga\Desktop\FB\FlappyBird.dll

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FlappyBird
{

    public class Ground : Drawable
    {
      public Sprite Ground1;
      public Sprite Ground2;
      public Sprite Ground3;
      public bool Enabled = true;
      public RotatedRectangle CollisionRectangle;

      public Ground()
      {
        this.Ground1 = SpriteManager.Create("ground");
        this.Ground1.Init();
        this.Ground1.Origin = new Vector2(0.0f, (float) this.Ground1.H);
        this.Ground1.Position = new Vector2(0.0f, 820f);
        this.Ground1.Scale = 1.7f;
        this.Ground2 = SpriteManager.Create("ground");
        this.Ground2.Init();
        this.Ground2.Origin = new Vector2(0.0f, (float) this.Ground2.H);
        this.Ground2.Position = new Vector2((float) this.Ground1.W * 1.7f, 820f);
        this.Ground2.Scale = 1.7f;
        this.Ground3 = SpriteManager.Create("ground");
        this.Ground3.Init();
        this.Ground3.Origin = new Vector2(0.0f, (float) this.Ground3.H);
        this.Ground3.Position = new Vector2((float) this.Ground1.W * 1.7f, 820f);
        this.Ground3.Scale = 1.7f;
        this.CollisionRectangle = new RotatedRectangle(new Rectangle(-4000, 800 - (int) ((double) this.Ground3.Height - 20.0), 8000, (int) this.Ground3.Height), 0.0f);
      }

      public override void Update(float delta)
      {
        base.Update(delta);
        if (!this.Enabled)
          return;
        this.Ground1.Position.X -= 200f * delta;
        this.Ground2.Position.X -= 200f * delta;
        this.Ground3.Position.X -= 200f * delta;
        if ((double) this.Ground1.Position.X >= (double) -this.Ground1.W * (double) this.Ground1.Scale)
          return;
        this.Ground1.Position.X = this.Ground3.Position.X + (float) this.Ground3.W * this.Ground1.Scale;
        Sprite ground3 = this.Ground3;
        this.Ground3 = this.Ground1;
        this.Ground1 = this.Ground2;
        this.Ground2 = ground3;
      }

      public override void Draw(SpriteBatch spriteBatch)
      {
        VirtualView.DrawTiled(this.Ground1, spriteBatch, false);
      
      }
    }
}
