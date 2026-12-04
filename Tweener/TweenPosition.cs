// Decompiled with JetBrains decompiler
// Type: FlappyBird.Tweener.TweenPosition
// Assembly: FlappyBird, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D5EDC556-1971-420F-9EEF-42EFB211B7FE
// Assembly location: C:\Users\zakga\Desktop\FB\FlappyBird.dll

using Microsoft.Xna.Framework;

namespace FlappyBird.Tweener
{

    public class TweenPosition : FlappyBird.Tweener.Tweener
    {
      public Vector2 from = Vector2.Zero;
      public Vector2 to = Vector2.Zero;
      private Drawable mDrawable;

      public Vector2 position
      {
        get => this.mDrawable.Position;
        set
        {
          this.mDrawable.Position.X = value.X;
          this.mDrawable.Position.Y = value.Y;
        }
      }

      protected override void Initialize()
      {
      }

      public override void OnUpdate(float factor, bool isFinished)
      {
        Vector2 vector2 = this.from * (1f - factor) + this.to * factor;
        this.mDrawable.Position.X = vector2.X;
        this.mDrawable.Position.Y = vector2.Y;
      }

      public static TweenPosition Begin(Drawable entity, float duration, Vector2 dest)
      {
        TweenPosition tween = FlappyBird.Tweener.Tweener.Begin<TweenPosition>(entity, duration);
        tween.mDrawable = entity;
        tween.from = tween.position;
        tween.to = dest;
        if ((double) duration <= 0.0)
        {
          tween.Sample(1f, true);
          tween.IsActive = false;
        }
        entity.SetTweenerPosition(tween);
        return tween;
      }
    }
}
