// Decompiled with JetBrains decompiler
// Type: FlappyBird.RotatedRectangle
// Assembly: FlappyBird, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D5EDC556-1971-420F-9EEF-42EFB211B7FE
// Assembly location: C:\Users\zakga\Desktop\FB\FlappyBird.dll

using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FlappyBird
{

    public class RotatedRectangle
    {
      public Rectangle CollisionRectangle;
      public float Rotation;
      public Vector2 Origin;

      public RotatedRectangle(Rectangle theRectangle, float theInitialRotation)
      {
        this.CollisionRectangle = theRectangle;
        this.Rotation = theInitialRotation;
        this.Origin = new Vector2((float) (theRectangle.Width / 2), (float) (theRectangle.Height / 2));
      }

      public void ChangePosition(int theXPositionAdjustment, int theYPositionAdjustment)
      {
        this.CollisionRectangle.X += theXPositionAdjustment;
        this.CollisionRectangle.Y += theYPositionAdjustment;
      }

      public bool Intersects(Rectangle theRectangle)
      {
        return this.Intersects(new RotatedRectangle(theRectangle, 0.0f));
      }

      public bool Intersects(RotatedRectangle theRectangle)
      {
        foreach (Vector2 aAxis in new List<Vector2>()
        {
          this.UpperRightCorner() - this.UpperLeftCorner(),
          this.UpperRightCorner() - this.LowerRightCorner(),
          theRectangle.UpperLeftCorner() - theRectangle.LowerLeftCorner(),
          theRectangle.UpperLeftCorner() - theRectangle.UpperRightCorner()
        })
        {
          if (!this.IsAxisCollision(theRectangle, aAxis))
            return false;
        }
        return true;
      }

      private bool IsAxisCollision(RotatedRectangle theRectangle, Vector2 aAxis)
      {
        List<int> source1 = new List<int>();
        source1.Add(this.GenerateScalar(theRectangle.UpperLeftCorner(), aAxis));
        source1.Add(this.GenerateScalar(theRectangle.UpperRightCorner(), aAxis));
        source1.Add(this.GenerateScalar(theRectangle.LowerLeftCorner(), aAxis));
        source1.Add(this.GenerateScalar(theRectangle.LowerRightCorner(), aAxis));
        List<int> source2 = new List<int>();
        source2.Add(this.GenerateScalar(this.UpperLeftCorner(), aAxis));
        source2.Add(this.GenerateScalar(this.UpperRightCorner(), aAxis));
        source2.Add(this.GenerateScalar(this.LowerLeftCorner(), aAxis));
        source2.Add(this.GenerateScalar(this.LowerRightCorner(), aAxis));
        int num1 = source1.Min();
        int num2 = source1.Max();
        int num3 = source2.Min();
        int num4 = source2.Max();
        return num3 <= num2 && num4 >= num2 || num1 <= num4 && num2 >= num4;
      }

      private int GenerateScalar(Vector2 theRectangleCorner, Vector2 theAxis)
      {
        float num = (float) ((double) theRectangleCorner.X * (double) theAxis.X + (double) theRectangleCorner.Y * (double) theAxis.Y) / (float) ((double) theAxis.X * (double) theAxis.X + (double) theAxis.Y * (double) theAxis.Y);
        Vector2 vector2 = new Vector2(num * theAxis.X, num * theAxis.Y);
        return (int) (float) ((double) theAxis.X * (double) vector2.X + (double) theAxis.Y * (double) vector2.Y);
      }

      private Vector2 RotatePoint(Vector2 thePoint, Vector2 theOrigin, float theRotation)
      {
        return new Vector2()
        {
          X = (float) ((double) theOrigin.X + ((double) thePoint.X - (double) theOrigin.X) * Math.Cos((double) theRotation) - ((double) thePoint.Y - (double) theOrigin.Y) * Math.Sin((double) theRotation)),
          Y = (float) ((double) theOrigin.Y + ((double) thePoint.Y - (double) theOrigin.Y) * Math.Cos((double) theRotation) + ((double) thePoint.X - (double) theOrigin.X) * Math.Sin((double) theRotation))
        };
      }

      public Vector2 UpperLeftCorner()
      {
        Vector2 thePoint = new Vector2((float) this.CollisionRectangle.Left, (float) this.CollisionRectangle.Top);
        return this.RotatePoint(thePoint, thePoint + this.Origin, this.Rotation);
      }

      public Vector2 UpperRightCorner()
      {
        Vector2 thePoint = new Vector2((float) this.CollisionRectangle.Right, (float) this.CollisionRectangle.Top);
        return this.RotatePoint(thePoint, thePoint + new Vector2(-this.Origin.X, this.Origin.Y), this.Rotation);
      }

      public Vector2 LowerLeftCorner()
      {
        Vector2 thePoint = new Vector2((float) this.CollisionRectangle.Left, (float) this.CollisionRectangle.Bottom);
        return this.RotatePoint(thePoint, thePoint + new Vector2(this.Origin.X, -this.Origin.Y), this.Rotation);
      }

      public Vector2 LowerRightCorner()
      {
        Vector2 thePoint = new Vector2((float) this.CollisionRectangle.Right, (float) this.CollisionRectangle.Bottom);
        return this.RotatePoint(thePoint, thePoint + new Vector2(-this.Origin.X, -this.Origin.Y), this.Rotation);
      }

      public int X => this.CollisionRectangle.X;

      public int Y => this.CollisionRectangle.Y;

      public int Width => this.CollisionRectangle.Width;

      public int Height => this.CollisionRectangle.Height;
    }
}
