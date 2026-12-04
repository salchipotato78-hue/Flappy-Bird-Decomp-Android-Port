// Decompiled with JetBrains decompiler
// Type: FlappyBird.Tweener.Tweener
// Assembly: FlappyBird, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D5EDC556-1971-420F-9EEF-42EFB211B7FE
// Assembly location: C:\Users\zakga\Desktop\FB\FlappyBird.dll

using Microsoft.Xna.Framework;
using System;

namespace FlappyBird.Tweener
{

    public abstract class Tweener
    {
      public bool IsActive;
      public FlappyBird.Tweener.Tweener.OnFinished onFinished;
      public FlappyBird.Tweener.Tweener.Method method;
      public FlappyBird.Tweener.Tweener.Style style;
      public float delay;
      public float duration = 1f;
      public bool steeperCurves;
      public int tweenGroup;
      private bool mStarted;
      private float mStartTime;
      private float mDuration;
      private float mAmountPerDelta = 1f;
      private float mFactor;
      private float time;

      public float amountPerDelta
      {
        get
        {
          if ((double) this.mDuration != (double) this.duration)
          {
            this.mDuration = this.duration;
            this.mAmountPerDelta = Math.Abs((double) this.duration > 0.0 ? 1f / this.duration : 1000f);
          }
          return this.mAmountPerDelta;
        }
      }

      public float tweenFactor => this.mFactor;

      protected virtual void Initialize() => this.Update(0.0f);

      public void Update(float delta)
      {
        this.time += delta;
        if (!this.mStarted)
        {
          this.mStarted = true;
          this.mStartTime = this.time + this.delay;
        }
        if ((double) this.time < (double) this.mStartTime)
          return;
        this.mFactor += this.amountPerDelta * delta;
        if (this.style == FlappyBird.Tweener.Tweener.Style.Loop)
        {
          if ((double) this.mFactor > 1.0)
            this.mFactor -= (float) Math.Floor((double) this.mFactor);
        }
        else if (this.style == FlappyBird.Tweener.Tweener.Style.PingPong)
        {
          if ((double) this.mFactor > 1.0)
          {
            this.mFactor = (float) (1.0 - ((double) this.mFactor - Math.Floor((double) this.mFactor)));
            this.mAmountPerDelta = -this.mAmountPerDelta;
          }
          else if ((double) this.mFactor < 0.0)
          {
            this.mFactor = -this.mFactor;
            this.mFactor -= (float) Math.Floor((double) this.mFactor);
            this.mAmountPerDelta = -this.mAmountPerDelta;
          }
        }
        if (this.style == FlappyBird.Tweener.Tweener.Style.Once && ((double) this.mFactor > 1.0 || (double) this.mFactor < 0.0))
        {
          this.mFactor = MathHelper.Clamp(this.mFactor, 0.0f, 1f);
          this.Sample(this.mFactor, true);
          if (this.onFinished != null && this.IsActive)
            this.onFinished(this);
          if (((double) this.mFactor != 1.0 || (double) this.mAmountPerDelta <= 0.0) && ((double) this.mFactor != 0.0 || (double) this.mAmountPerDelta >= 0.0))
            return;
          this.IsActive = false;
        }
        else
          this.Sample(this.mFactor, false);
      }

      private void OnDisable() => this.mStarted = false;

      public void Sample(float factor, bool isFinished)
      {
        float num1 = MathHelper.Clamp(factor, 0.0f, 1f);
        if (this.method == FlappyBird.Tweener.Tweener.Method.EaseIn)
        {
          num1 = 1f - (float) Math.Sin(Math.PI / 2.0 * (1.0 - (double) num1));
          if (this.steeperCurves)
            num1 *= num1;
        }
        else if (this.method == FlappyBird.Tweener.Tweener.Method.EaseOut)
        {
          num1 = (float) Math.Sin(Math.PI / 2.0 * (double) num1);
          if (this.steeperCurves)
          {
            float num2 = 1f - num1;
            num1 = (float) (1.0 - (double) num2 * (double) num2);
          }
        }
        else if (this.method == FlappyBird.Tweener.Tweener.Method.EaseInOut)
        {
          num1 -= (float) Math.Sin((double) num1 * 6.2831854820251465) / 6.28318548f;
          if (this.steeperCurves)
          {
            float num3 = (float) ((double) num1 * 2.0 - 1.0);
            float num4 = (float) Math.Sign(num3);
            float num5 = 1f - Math.Abs(num3);
            float num6 = (float) (1.0 - (double) num5 * (double) num5);
            num1 = (float) ((double) num4 * (double) num6 * 0.5 + 0.5);
          }
        }
        else if (this.method == FlappyBird.Tweener.Tweener.Method.BounceIn)
          num1 = this.BounceLogic(num1);
        else if (this.method == FlappyBird.Tweener.Tweener.Method.BounceOut)
          num1 = 1f - this.BounceLogic(1f - num1);
        this.OnUpdate(num1, isFinished);
      }

      private float BounceLogic(float val)
      {
        val = (double) val >= 0.36363598704338074 ? ((double) val >= 0.72727197408676147 ? ((double) val >= 0.909089982509613 ? (float) (121.0 / 16.0 * (double) (val -= 0.9545454f) * (double) val + 63.0 / 64.0) : (float) (121.0 / 16.0 * (double) (val -= 0.818181f) * (double) val + 15.0 / 16.0)) : (float) (121.0 / 16.0 * (double) (val -= 0.545454f) * (double) val + 0.75)) : 7.5685f * val * val;
        return val;
      }

      public void Play(bool forward)
      {
        this.mAmountPerDelta = Math.Abs(this.amountPerDelta);
        if (!forward)
          this.mAmountPerDelta = -this.mAmountPerDelta;
        this.IsActive = true;
      }

      public void Reset()
      {
        this.mStarted = false;
        this.mFactor = (double) this.mAmountPerDelta < 0.0 ? 1f : 0.0f;
        this.Sample(this.mFactor, false);
      }

      public void Toggle()
      {
        this.mAmountPerDelta = (double) this.mFactor <= 0.0 ? Math.Abs(this.amountPerDelta) : -this.amountPerDelta;
        this.IsActive = true;
      }

      public abstract void OnUpdate(float factor, bool isFinished);

      public static T Begin<T>(Drawable entity, float duration) where T : FlappyBird.Tweener.Tweener, new()
      {
        T obj = new T();
        obj.mStarted = false;
        obj.duration = duration;
        obj.mFactor = 0.0f;
        obj.mAmountPerDelta = Math.Abs(obj.mAmountPerDelta);
        obj.style = FlappyBird.Tweener.Tweener.Style.Once;
        obj.onFinished = (FlappyBird.Tweener.Tweener.OnFinished) null;
        obj.IsActive = true;
        return obj;
      }

      public enum Method
      {
        Linear,
        EaseIn,
        EaseOut,
        EaseInOut,
        BounceIn,
        BounceOut,
      }

      public enum Style
      {
        Once,
        Loop,
        PingPong,
      }

      public delegate void OnFinished(FlappyBird.Tweener.Tweener tween);
    }
}
