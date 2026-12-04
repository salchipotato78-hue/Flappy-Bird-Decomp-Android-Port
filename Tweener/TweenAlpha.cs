// Decompiled with JetBrains decompiler
// Type: FlappyBird.Tweener.TweenAlpha
// Assembly: FlappyBird, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D5EDC556-1971-420F-9EEF-42EFB211B7FE
// Assembly location: C:\Users\zakga\Desktop\FB\FlappyBird.dll

using Microsoft.Xna.Framework;

namespace FlappyBird.Tweener
{

    public class TweenAlpha : FlappyBird.Tweener.Tweener
    {
      public float from = 1f;
      public float to = 1f;
      private Drawable mDrawable;
      public Color Color;

      public float alpha
      {
        get => this.mDrawable != null ? this.mDrawable.Alpha / (float) byte.MaxValue : 0.0f;
        set
        {
          if (this.mDrawable == null)
            return;
          this.mDrawable.Color = this.Color * value;
        }
      }

      protected override void Initialize() => base.Initialize();

      public override void OnUpdate(float factor, bool isFinished)
      {
        if (!this.IsActive)
          return;
        this.alpha = MathHelper.Lerp(this.from, this.to, factor);
      }

      public static TweenAlpha Begin(Drawable entity, float duration, float alpha)
      {
        TweenAlpha tween = FlappyBird.Tweener.Tweener.Begin<TweenAlpha>(entity, duration);
        tween.mDrawable = entity;
        if (tween.mDrawable != null)
          tween.Color = tween.mDrawable.Color;
        tween.from = tween.alpha;
        tween.to = alpha;
        if ((double) duration <= 0.0)
        {
          tween.Sample(1f, true);
          tween.IsActive = false;
        }
        entity.SetTweener(tween);
        return tween;
      }
    }
}
