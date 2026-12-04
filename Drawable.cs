// Decompiled with JetBrains decompiler
// Type: FlappyBird.Drawable
// Assembly: FlappyBird, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D5EDC556-1971-420F-9EEF-42EFB211B7FE
// Assembly location: C:\Users\zakga\Desktop\FB\FlappyBird.dll

using FlappyBird.Tweener;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FlappyBird
{

    public abstract class Drawable
    {
      private Color _color = Color.White;
      public Vector2 Origin;
      private TweenAlpha _tweenAlpha;
      private TweenPosition _tweenPosition;
      public Vector2 Position;
      public float Scale = 1f;
      private float _rotation;

      public Color Color
      {
        get => this._color;
        set => this._color = value;
      }

      public float Alpha
      {
        get => (float) this._color.A;
        set
        {
          this._color = new Color((float) this._color.R, (float) this._color.G, (float) this._color.B, value);
        }
      }

      public virtual void Draw(SpriteBatch spriteBatch)
      {
      }

      public virtual void Update(float delta)
      {
        if (this._tweenAlpha != null)
          this._tweenAlpha.Update(delta);
        if (this._tweenPosition == null)
          return;
        this._tweenPosition.Update(delta);
      }

      public void SetTweener(TweenAlpha tween) => this._tweenAlpha = tween;

      public void SetTweenerPosition(TweenPosition tween) => this._tweenPosition = tween;

      public float Rotation
      {
        get => this._rotation;
        set => this._rotation = (float) (3.1415927410125732 * (double) value / 180.0);
      }

      public void SetRadian(float rotation) => this._rotation = rotation;

      public void SetDegree(float rotation)
      {
        this._rotation = (float) (3.1415927410125732 * (double) rotation / 180.0);
      }

      public float GetDegree() => (float) (180.0 * (double) this._rotation / 3.1415927410125732);
    }
}
