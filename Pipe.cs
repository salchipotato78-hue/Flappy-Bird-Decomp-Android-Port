// Decompiled with JetBrains decompiler
// Type: FlappyBird.Pipe
// Assembly: FlappyBird, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D5EDC556-1971-420F-9EEF-42EFB211B7FE
// Assembly location: C:\Users\zakga\Desktop\FB\FlappyBird.dll

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace FlappyBird
{

    internal class Pipe : Drawable
    {
      public const float SPACING = 162.162155f;
      public const float MIN = 120f;
      public const float MAX = 420f;
      private Sprite _upPipe;
      private Sprite _downPipe;
      public RotatedRectangle _upCollision;
      public RotatedRectangle _downCollision;

      public event Action<Pipe> onScreenReached;

      public event Action<Pipe> onLeaveScreen;

      public event Action onPassedBird;

      public Pipe()
      {
        float y = (float) new Random().Next(120, 420);
        this._upPipe = SpriteManager.Create("greenpipedown");
        this._upPipe.Origin = new Vector2(this._upPipe.Width / 2f, this._upPipe.Height);
        this._upPipe.Position = new Vector2(System.Math.Max(800f, VirtualView.Right + 60f), y);
        this._upPipe.Scale = 1.7f;
        this._downPipe = SpriteManager.Create("greenpipeup");
        this._downPipe.Origin = new Vector2(this._downPipe.Width / 2f, 0.0f);
        this._downPipe.Position = new Vector2(System.Math.Max(800f, VirtualView.Right + 60f), y + 162.162155f);
        this._downPipe.Scale = 1.7f;
        this._upCollision = new RotatedRectangle(new Rectangle(), 0.0f);
        this._downCollision = new RotatedRectangle(new Rectangle(), 0.0f);
      }

      public void InitPipe()
      {
        this._upPipe.Position.X = this.Position.X;
        this._downPipe.Position.X = this.Position.X;
      }

      public override void Update(float delta)
      {
        base.Update(delta);
        bool flag1 = true;
        if ((double) this._upPipe.Position.X < VirtualView.Right)
          flag1 = false;
        bool flag2 = true;
        if ((double) this._upPipe.Position.X > 150.0)
          flag2 = false;
        this._upPipe.Position.X -= 200f * delta;
        this._downPipe.Position.X -= 200f * delta;
        this.Position = this._upPipe.Position;
        if (flag1 && (double) this._upPipe.Position.X < VirtualView.Right && this.onScreenReached != null)
          this.onScreenReached(this);
        if (!flag2 && (double) this._upPipe.Position.X < 150.0 && this.onPassedBird != null)
          this.onPassedBird();
        if ((double) this._upPipe.Position.X < VirtualView.Left - 200.0 && this.onLeaveScreen != null)
          this.onLeaveScreen(this);
        this._upCollision.CollisionRectangle = new Rectangle((int) ((double) this.Position.X - (double) this._upPipe.Width / 2.0 + 3.0), (int) ((double) this._upPipe.Position.Y - (double) this._upPipe.Height), (int) this._upPipe.Width - 6, (int) this._upPipe.Height);
        this._downCollision.CollisionRectangle = new Rectangle((int) ((double) this.Position.X - (double) this._downPipe.Width / 2.0 + 3.0), (int) this._downPipe.Position.Y, (int) this._downPipe.Width - 6, (int) this._downPipe.Height);
      }

      public override void Draw(SpriteBatch spriteBatch)
      {
        base.Draw(spriteBatch);
        this._upPipe.Draw(spriteBatch);
        this._downPipe.Draw(spriteBatch);
      }

      public bool CanCheck()
      {
        return (double) this._upPipe.Position.X - (double) this._upPipe.Width / 2.0 < 240.0;
      }
    }
}
