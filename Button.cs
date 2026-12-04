// Decompiled with JetBrains decompiler
// Type: FlappyBird.Button
// Assembly: FlappyBird, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D5EDC556-1971-420F-9EEF-42EFB211B7FE
// Assembly location: C:\Users\zakga\Desktop\FB\FlappyBird.dll

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input.Touch;
using System;

namespace FlappyBird
{

    public class Button : Drawable
    {
      private Sprite _sprite;
      private bool _screenTouched;
      private bool _buttonTouched;
      public bool Enabled = true;
      public bool UseSoundInstance;
      public bool NoSound;

      public event Action onClick;

      public Vector2 Position
      {
        get => this._sprite.Position;
        set => this._sprite.Position = value;
      }

      public float Scale
      {
        get => this._sprite.Scale;
        set => this._sprite.Scale = value;
      }

      public float Height => (float) this._sprite.H * this.Scale;

      public Color TintColor
      {
        get => this._sprite.Color;
        set => this._sprite.Color = value;
      }

      public Button(string spriteName) => this._sprite = SpriteManager.Create(spriteName);

      public override void Draw(SpriteBatch spriteBatch)
      {
        if (!this.Enabled)
          return;
        this._sprite.Draw(spriteBatch);
      }

      public override void Update(float delta)
      {
        base.Update(delta);
        if (!this.Enabled)
          return;
        TouchCollection state = TouchPanel.GetState();
        if (state.Count >= 1 && !this._screenTouched)
        {
          this._screenTouched = true;
          TouchLocation touchLocation = state[0];
          int x = (int) VirtualView.ToVirtualX(touchLocation.Position.X);
          int y = (int) VirtualView.ToVirtualY(touchLocation.Position.Y);
          if (!this._buttonTouched && new Rectangle((int) this._sprite.Position.X - (int) ((double) this._sprite.Width / 2.0), (int) this._sprite.Position.Y - (int) ((double) this._sprite.Height / 2.0), (int) this._sprite.Width, (int) this._sprite.Height).Contains(x, y))
          {
            this._buttonTouched = true;
            this.Position = new Vector2(this.Position.X, this.Position.Y + 3f);
          }
        }
        else if (state.Count == 0 && this._buttonTouched)
        {
          this.Position = new Vector2(this.Position.X, this.Position.Y - 3f);
          this._buttonTouched = false;
          if (Game.SOUND_ENABLED && !this.NoSound)
          {
            if (!this.UseSoundInstance)
              Game.SFXSwooshing.Play();
            else
              Game.SFXSwooshingInstance.Play();
          }
          if (this.onClick != null)
            this.onClick();
        }
        if (state.Count != 0)
          return;
        this._screenTouched = false;
      }
    }
}
