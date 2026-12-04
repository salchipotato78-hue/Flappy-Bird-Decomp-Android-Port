// Decompiled with JetBrains decompiler
// Type: FlappyBird.WaveBird
// Assembly: FlappyBird, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D5EDC556-1971-420F-9EEF-42EFB211B7FE
// Assembly location: C:\Users\zakga\Desktop\FB\FlappyBird.dll

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input.Touch;
using System;

namespace FlappyBird
{

    public class WaveBird : Drawable
    {
      private const float FLAPPING_SPEED = 0.13f;
      private const float GRAVITY = 1820f;
      private const float MAX_VELOCITY = 660f;
      private const float JUMP_FORCE = -520f;
      private const float FLAPPING_DECREASE = 1.35f;
      private const float ROTATION_SPEED = 500f;
      private float _flapSpeed = 0.13f;
      private Sprite[] _bird;
      private float _timer;
      private int _index = 1;
      private bool _flag;
      private float _sinus;
      private float _offset;
      private bool _gameMode;
      public RotatedRectangle CollisionRectangle;
      public bool Enabled = true;
      private float _velocity;
      private bool _touched;
      private bool _firstFrame = true;

      public Sprite Sprite => this._bird[this._index];

      public void EnableGameMode()
      {
        this._gameMode = true;
        this._offset = 0.0f;
      }

      public WaveBird()
      {
        string str;
        switch (new Random().Next(0, 3))
        {
          case 0:
            str = "yellow";
            break;
          case 1:
            str = "red";
            break;
          default:
            str = "blue";
            break;
        }
        this._bird = new Sprite[3];
        this._bird[0] = SpriteManager.Create(str + "bird1");
        this._bird[1] = SpriteManager.Create(str + "bird2");
        this._bird[2] = SpriteManager.Create(str + "bird3");
        foreach (Drawable drawable in this._bird)
          drawable.Scale = 1.7f;
        this.CollisionRectangle = new RotatedRectangle(new Rectangle(), 0.0f);
      }

      public override void Draw(SpriteBatch spriteBatch)
      {
        this._bird[this._index].Position.X = this.Position.X;
        this._bird[this._index].Position.Y = this.Position.Y + this._offset * 5.5f;
        this._bird[this._index].SetRadian(this.Rotation);
        this._bird[this._index].Draw(spriteBatch);
      }

      public override void Update(float delta)
      {
        base.Update(delta);
        if (!this._gameMode)
        {
          this._sinus += delta;
          this._offset = (float) Math.Sin((double) this._sinus * 8.5);
        }
        this._timer += delta;
        if ((double) this._timer > (double) this._flapSpeed)
        {
          this._timer = 0.0f;
          if (!this._flag)
          {
            if (this._index != 2)
            {
              ++this._index;
            }
            else
            {
              --this._index;
              this._flag = true;
            }
          }
          else if (this._index != 0)
          {
            --this._index;
          }
          else
          {
            ++this._index;
            this._flag = false;
          }
        }
        if (!this._gameMode)
          return;
        this.UpdateGameMode(delta);
      }

      private void UpdateGameMode(float delta)
      {
        this._velocity += 1820f * delta;
        if ((double) this._velocity > 660.0)
          this._velocity = 660f;
        TouchCollection state = TouchPanel.GetState();
        this._flapSpeed += this._flapSpeed * 1.35f * delta;
        if ((state.Count >= 1 && !this._touched || this._firstFrame) && this.Enabled)
        {
          if (Game.SOUND_ENABLED)
            Game.SFXWing.Play();
          this._flapSpeed = 0.0325f;
          this._firstFrame = false;
          this._velocity = -520f;
          this._touched = true;
        }
        else if (state.Count == 0)
          this._touched = false;
        this.Position.Y += this._velocity * delta;
        this.Position.Y = MathHelper.Clamp(this.Position.Y, -10f, 612f);
        if ((double) this._velocity < 220.0)
          this.SetDegree(MathHelper.Max(this.GetDegree() - 500f * delta, -30f));
        else
          this.SetDegree(MathHelper.Min(this.GetDegree() + 250f * delta, 90f));
        this.CollisionRectangle.CollisionRectangle = new Rectangle((int) ((double) this.Position.X - (double) this._bird[0].Width / 2.0 + 6.0), (int) ((double) this.Position.Y - (double) this._bird[0].Height / 2.0 + 6.0), (int) this._bird[0].Width - 3, (int) this._bird[0].Height - 3);
        this.CollisionRectangle.Rotation = this.Rotation;
      }
    }
}
