// Decompiled with JetBrains decompiler
// Type: FlappyBird.Game
// Assembly: FlappyBird, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D5EDC556-1971-420F-9EEF-42EFB211B7FE
// Assembly location: C:\Users\zakga\Desktop\FB\FlappyBird.dll

using FlappyBird.Tweener;
using Microsoft.Advertising;
using Microsoft.Advertising.Mobile.Xna;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Input.Touch;
using SOMAWP7;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.IsolatedStorage;

namespace FlappyBird
{

    public class Game : Microsoft.Xna.Framework.Game
    {
      public const float SPEED = 200f;
      private const string ApplicationId = "b247d441-ff97-436c-a01c-0f9a79ffedf1";
      private const string AdUnitId = "10711773";
      public static Texture2D Texture;
      private Ground _ground;
      private GraphicsDeviceManager graphics;
      private SpriteBatch spriteBatch;
      private List<Drawable> _drawables;
      private List<Pipe> _pipes;
      public static SoundEffect SFXDie;
      public static SoundEffect SFXHit;
      public static SoundEffect SFXPoint;
      public static SoundEffect SFXSwooshing;
      public static SoundEffectInstance SFXSwooshingInstance;
      public static SoundEffect SFXWing;
      public static bool SOUND_ENABLED = true;
      public static bool IS_NIGHT = false;
      public static string ContentRoot = "Content";
      private Sprite _darkener;
      private Sprite _flash;
      private Sprite _daybackground;
      private Sprite _nightbackground;
      private bool _inGame;
      private IsolatedStorageSettings settings;
      private DrawableAd bannerAd;
      private bool pubState = true;
      private SomaAd somaAd;
      private Texture2D textureSomaAd;
      private string currentAdImageFileName = "";
      private Button _sfxOn;
      private Button _sfxOff;
      private WaveBird _gameBird;
      private bool _dead;
      private Sprite _gameOver;
      private Sprite _result;
      private Font _scoreLabel;
      private int _score;

      public Game()
      {
        this.graphics = new GraphicsDeviceManager((Microsoft.Xna.Framework.Game) this);
        this._drawables = new List<Drawable>();
        this._pipes = new List<Pipe>();
        this.graphics.PreferredBackBufferWidth = 480;
        this.graphics.PreferredBackBufferHeight = 800;
        this.graphics.IsFullScreen = true;
        this.graphics.SupportedOrientations = DisplayOrientation.Portrait | DisplayOrientation.LandscapeLeft | DisplayOrientation.LandscapeRight;
        this.Content.RootDirectory = ContentRoot;
        this.graphics.PreparingDeviceSettings += new EventHandler<PreparingDeviceSettingsEventArgs>(this.graphics_PreparingDeviceSettings);
        this.TargetElapsedTime = TimeSpan.FromTicks(166666L);
      }

      private void graphics_PreparingDeviceSettings(object sender, PreparingDeviceSettingsEventArgs e)
      {
        var mode = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode;
        e.GraphicsDeviceInformation.PresentationParameters.BackBufferWidth = mode.Width;
        e.GraphicsDeviceInformation.PresentationParameters.BackBufferHeight = mode.Height;
        e.GraphicsDeviceInformation.PresentationParameters.PresentationInterval = PresentInterval.One;
      }

      protected override void Initialize()
      {
        base.Initialize();
        VirtualView.Update(GraphicsDevice.PresentationParameters.BackBufferWidth, GraphicsDevice.PresentationParameters.BackBufferHeight);
        TouchPanel.EnabledGestures = GestureType.Tap;
        this.settings = IsolatedStorageSettings.ApplicationSettings;
        if (this.settings.Contains("sound_enabled"))
          Game.SOUND_ENABLED = (bool) this.settings["sound_enabled"];
        this._darkener = SpriteManager.Create("black");
        this._darkener.Scale = 30f;
        this._darkener.Position = new Vector2(240f, 400f);
        this._flash = SpriteManager.Create("white");
        this._flash.Scale = 30f;
        this._flash.Position = new Vector2(240f, 400f);
        this._flash.Color = new Color((int) byte.MaxValue, (int) byte.MaxValue, (int) byte.MaxValue, 0);
        this._daybackground = SpriteManager.Create("daybackground");
        this._daybackground.Scale = 1.7f;
        this._daybackground.Origin = new Vector2(0.0f, (float) this._daybackground.H);
        this._daybackground.Position = new Vector2(0.0f, 820f);
        this._nightbackground = SpriteManager.Create("nightbackground");
        this._nightbackground.Scale = 1.7f;
        this._nightbackground.Origin = new Vector2(0.0f, (float) this._nightbackground.H);
        this._nightbackground.Position = new Vector2(0.0f, 820f);
        this._ground = new Ground();
        this.CreateAd();
        this.Components.Add((IGameComponent) AdGameComponent.Current);
        this.InitializeMainMenu();
      }

      private void CreateAd()
      {
        int width = 480;
        int height = 80 /*0x50*/;
        int x = 0;
        int y = 0;
        AdGameComponent.Initialize((Microsoft.Xna.Framework.Game) this, "b247d441-ff97-436c-a01c-0f9a79ffedf1");
        this.bannerAd = AdGameComponent.Current.CreateAd("10711773", new Rectangle(x, y, width, height), true);
        this.bannerAd.ErrorOccurred += new EventHandler<AdErrorEventArgs>(this.bannerAd_ErrorOccurred);
        this.bannerAd.AdRefreshed += new EventHandler(this.bannerAd_AdRefreshed);
        AdGameComponent.Current.Enabled = true;
      }

      private void bannerAd_AdRefreshed(object sender, EventArgs e) => this.pubState = true;

      private void bannerAd_ErrorOccurred(object sender, AdErrorEventArgs e)
      {
        this.pubState = false;
        if (this.somaAd != null)
          return;
        this.somaAd = new SomaAd();
        this.somaAd.Adspace = 65825144;
        this.somaAd.Pub = 923867943;
        this.somaAd.AdSpaceHeight = 80 /*0x50*/;
        this.somaAd.AdSpaceWidth = 480;
        this.somaAd.GetAd();
      }

      private void InitializeMainMenu()
      {
        this._inGame = false;
        Sprite sprite = SpriteManager.Create("flappybird");
        sprite.Scale = 1.7f;
        sprite.Position = new Vector2(240f, 260f);
        this._drawables.Add((Drawable) sprite);
        Button button1 = new Button("rate");
        button1.Position = new Vector2(240f, 450f);
        button1.Scale = 1.7f;
        button1.onClick += (Action)(() => { });
        this._drawables.Add((Drawable) button1);
        this._sfxOn = new Button("sfx_on");
        this._sfxOn.UseSoundInstance = true;
        this._sfxOn.Position = new Vector2(440f, 110f);
        this._sfxOn.Scale = 1f;
        this._sfxOn.onClick += (Action) (() =>
        {
          Game.SFXSwooshingInstance.Stop();
          this._sfxOff.Enabled = true;
          this._sfxOn.Enabled = false;
          Game.SOUND_ENABLED = false;
          this.settings["sound_enabled"] = (object) Game.SOUND_ENABLED;
        });
        this._drawables.Add((Drawable) this._sfxOn);
        if (!Game.SOUND_ENABLED)
          this._sfxOn.Enabled = false;
        this._sfxOff = new Button("sfx_off");
        this._sfxOff.Position = new Vector2(440f, 110f);
        this._sfxOff.Scale = 1f;
        this._sfxOff.onClick += (Action) (() =>
        {
          this._sfxOn.Enabled = true;
          this._sfxOff.Enabled = false;
          Game.SOUND_ENABLED = true;
          this.settings["sound_enabled"] = (object) Game.SOUND_ENABLED;
        });
        this._drawables.Add((Drawable) this._sfxOff);
        if (Game.SOUND_ENABLED)
          this._sfxOff.Enabled = false;
        WaveBird waveBird = new WaveBird();
        waveBird.Position = new Vector2(240f, 345f);
        this._drawables.Add((Drawable) waveBird);
        Button button2 = new Button("play")
        {
          UseSoundInstance = true
        };
        button2.Position = new Vector2(VirtualView.Left + 130f, (float) (800.0 - (double) this._ground.Ground1.H * (double) this._ground.Ground1.Scale - (double) button2.Height / 2.0 + 14.0));
        button2.Scale = 1.7f;
        button2.onClick += (Action) (() =>
        {
          TweenAlpha tweenAlpha1 = TweenAlpha.Begin((Drawable) this._darkener, 0.4f, 1f);
          tweenAlpha1.Color = Color.White;
          tweenAlpha1.method = FlappyBird.Tweener.Tweener.Method.EaseOut;
          TweenAlpha tweenAlpha2 = tweenAlpha1;
          tweenAlpha2.onFinished = tweenAlpha2.onFinished + (FlappyBird.Tweener.Tweener.OnFinished) (param0 =>
          {
            this._drawables.Clear();
            this.InitializeGame();
          });
        });
        this._drawables.Add((Drawable) button2);
        Button button3 = new Button("rank");
        button3.Position = new Vector2(VirtualView.Right - 130f, (float) (800.0 - (double) this._ground.Ground1.H * (double) this._ground.Ground1.Scale - (double) button3.Height / 2.0 + 14.0));
        button3.Scale = 1.7f;
        button3.onClick += (Action) (() =>
        {
          int num = 0;
          if (this.settings.Contains("best"))
            num = (int) this.settings["best"];
        });
        this._drawables.Add((Drawable) button3);
        TweenAlpha tweenAlpha = TweenAlpha.Begin((Drawable) this._darkener, 0.25f, 0.0f);
        tweenAlpha.method = FlappyBird.Tweener.Tweener.Method.EaseOut;
        tweenAlpha.delay = 0.5f;
      }

      private void InitializeGame()
      {
        try
        {
          this.Components.Remove((IGameComponent) AdGameComponent.Current);
        }
        catch
        {
        }
        if (this._inGame)
          return;
        this._inGame = true;
        if (new Random().Next(0, 1) == 0)
          Game.IS_NIGHT = !Game.IS_NIGHT;
        TweenAlpha.Begin((Drawable) this._darkener, 0.4f, 0.0f).method = FlappyBird.Tweener.Tweener.Method.EaseOut;
        Sprite getReady = SpriteManager.Create("getready");
        getReady.Scale = 1.7f;
        getReady.Position = new Vector2(240f, 250f);
        this._drawables.Add((Drawable) getReady);
        this._gameOver = SpriteManager.Create("gameover");
        this._gameOver.Scale = 1.7f;
        this._gameOver.Position = new Vector2(240f, 220f);
        this._gameOver.Color = new Color((int) byte.MaxValue, (int) byte.MaxValue, (int) byte.MaxValue, 0);
        this._drawables.Add((Drawable) this._gameOver);
        Sprite instructions = SpriteManager.Create("instructions");
        instructions.Scale = 1.5f;
        instructions.Position = new Vector2(240f, 415f);
        this._drawables.Add((Drawable) instructions);
        this._gameBird = new WaveBird();
        this._gameBird.Position = new Vector2(150f, 400f);
        this._drawables.Add((Drawable) this._gameBird);
        Button begin = new Button("white");
        begin.NoSound = true;
        begin.TintColor = new Color(0, 0, 0, 0);
        begin.Scale = 50f;
        begin.onClick += (Action) (() =>
        {
          TweenAlpha tweenAlpha1 = TweenAlpha.Begin((Drawable) instructions, 0.35f, 0.0f);
          tweenAlpha1.Color = Color.White;
          tweenAlpha1.method = FlappyBird.Tweener.Tweener.Method.EaseOut;
          Pipe pipe = new Pipe();
          pipe.onScreenReached += new Action<Pipe>(this.firstPipe_onScreenReached);
          pipe.onLeaveScreen += new Action<Pipe>(this.firstPipe_onLeaveScreen);
          pipe.onPassedBird += new Action(this.firstPipe_onPassedBird);
          this._pipes.Add(pipe);
          TweenAlpha tweenAlpha2 = TweenAlpha.Begin((Drawable) getReady, 0.35f, 0.0f);
          tweenAlpha2.Color = Color.White;
          tweenAlpha2.method = FlappyBird.Tweener.Tweener.Method.EaseOut;
          this._gameBird.EnableGameMode();
          this._drawables.Remove((Drawable) begin);
        });
        this._drawables.Add((Drawable) begin);
        this._scoreLabel = new Font(Font.eAlignment.CENTER, this.Content.Load<SpriteFont>("tinybox"));
        this._scoreLabel.Position = new Vector2(240f, 135f);
        this._scoreLabel.Scale = 1f;
        this._scoreLabel.Text = "0";
        this._scoreLabel.Color = Color.White;
        this._drawables.Add((Drawable) this._scoreLabel);
        this._result = SpriteManager.Create("result");
        this._result.Scale = 1.7f;
        this._result.Position = new Vector2(240f, 380f);
        this._result.Color = new Color((int) byte.MaxValue, (int) byte.MaxValue, (int) byte.MaxValue, 0);
        this._drawables.Add((Drawable) this._result);
      }

      private void firstPipe_onPassedBird()
      {
        if (Game.SOUND_ENABLED)
          Game.SFXPoint.Play();
        this._scoreLabel.Text = (++this._score).ToString();
      }

      private void firstPipe_onLeaveScreen(Pipe obj) => this._pipes.Remove(obj);

      private void firstPipe_onScreenReached(Pipe obj)
      {
        Pipe pipe = new Pipe();
        pipe.Position.X = obj.Position.X + 261.777771f;
        pipe.InitPipe();
        pipe.onScreenReached += new Action<Pipe>(this.firstPipe_onScreenReached);
        pipe.onPassedBird += new Action(this.firstPipe_onPassedBird);
        this._pipes.Add(pipe);
      }

      protected override void LoadContent()
      {
        this.spriteBatch = new SpriteBatch(this.GraphicsDevice);
        Game.SFXDie = this.Content.Load<SoundEffect>("sfx_die");
        Game.SFXHit = this.Content.Load<SoundEffect>("sfx_hit");
        Game.SFXPoint = this.Content.Load<SoundEffect>("sfx_point");
        Game.SFXSwooshing = this.Content.Load<SoundEffect>("sfx_swooshing");
        Game.SFXSwooshingInstance = Game.SFXSwooshing.CreateInstance();
        Game.SFXWing = this.Content.Load<SoundEffect>("sfx_wing");
        Game.Texture = this.Content.Load<Texture2D>("spritesheet");
        SpriteManager.Init();
      }

      protected override void UnloadContent()
      {
      }

      protected override void Update(GameTime gameTime)
      {
        VirtualView.Update(GraphicsDevice.PresentationParameters.BackBufferWidth, GraphicsDevice.PresentationParameters.BackBufferHeight);
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed)
        {
          if (this._dead || this._inGame)
          {
            this._drawables.Clear();
            this._pipes.Clear();
            this._dead = false;
            this._inGame = false;
            try
            {
              this.Components.Add((IGameComponent) AdGameComponent.Current);
            }
            catch
            {
            }
            this._gameBird.Enabled = true;
            this._ground.Enabled = true;
            this._score = 0;
            this.InitializeMainMenu();
          }
          else
            this.Exit();
        }
        float totalSeconds = (float) gameTime.ElapsedGameTime.TotalSeconds;
        for (int index = 0; index < this._drawables.Count; ++index)
          this._drawables[index].Update(totalSeconds);
        if (this._inGame && this._gameBird != null && this._gameBird.CollisionRectangle.Intersects(this._ground.CollisionRectangle))
          this.Die();
        if (!this._dead)
        {
          for (int index = 0; index < this._pipes.Count; ++index)
          {
            this._pipes[index].Update(totalSeconds);
            if (this._pipes[index].CanCheck())
            {
              if (this._gameBird.CollisionRectangle.Intersects(this._pipes[index]._upCollision))
                this.Die();
              else if (this._gameBird.CollisionRectangle.Intersects(this._pipes[index]._downCollision))
                this.Die();
            }
          }
        }
        this._ground.Update(totalSeconds);
        this._darkener.Update(totalSeconds);
        this._flash.Update(totalSeconds);
        if (!this.pubState && (!this._inGame || this._score >= 30))
        {
          Vector2 vector2_1 = new Vector2(0.0f, 0.0f);
          Vector2 vector2_2 = new Vector2((float) this.GraphicsDevice.PresentationParameters.BackBufferWidth, 80f);
          while (TouchPanel.IsGestureAvailable)
          {
            GestureSample gestureSample = TouchPanel.ReadGesture();
            if (gestureSample.GestureType == GestureType.Tap && this.somaAd != null && this.somaAd.Uri != "" && this.textureSomaAd != null)
            {
              Vector2 position = gestureSample.Position;
              if ((double) position.X >= 0.0 && (double) position.X < (double) vector2_2.X && (double) position.Y >= (double) vector2_1.Y && (double) position.Y < (double) vector2_1.Y + (double) vector2_2.Y)
              {
                return;
              }
            }
          }
          if (this.somaAd != null && this.somaAd.Status == "success" && this.somaAd.AdImageFileName != null)
          {
            if (this.somaAd.ImageOK)
            {
              try
              {
                if (this.currentAdImageFileName != this.somaAd.AdImageFileName)
                {
                  this.currentAdImageFileName = this.somaAd.AdImageFileName;
                  IsolatedStorageFile storeForApplication = IsolatedStorageFile.GetUserStoreForApplication();
                  IsolatedStorageFileStream storageFileStream = new IsolatedStorageFileStream(this.somaAd.AdImageFileName, FileMode.Open, storeForApplication);
                  this.textureSomaAd = this.Content.Load<Texture2D>("sampleAd");
                  this.textureSomaAd = Texture2D.FromStream(this.GraphicsDevice, (Stream) storageFileStream);
                  storageFileStream.Close();
                  storageFileStream.Dispose();
                  storeForApplication.Dispose();
                }
              }
              catch (IsolatedStorageException ex)
              {
                string message = ex.Message;
              }
            }
          }
        }
        base.Update(gameTime);
      }

      private void Die()
      {
        AdGameComponent.Current.Enabled = true;
        this._inGame = false;
        try
        {
          this.Components.Add((IGameComponent) AdGameComponent.Current);
        }
        catch
        {
        }
        this._dead = true;
        this._gameBird.Enabled = false;
        this._ground.Enabled = false;
        TweenAlpha ta = TweenAlpha.Begin((Drawable) this._flash, 0.1f, 1f);
        ta.Color = Color.White;
        ta.method = FlappyBird.Tweener.Tweener.Method.EaseOut;
        TweenAlpha tweenAlpha1 = ta;
        tweenAlpha1.onFinished = tweenAlpha1.onFinished + (FlappyBird.Tweener.Tweener.OnFinished) (param0 =>
        {
          TweenAlpha tweenAlpha2 = TweenAlpha.Begin((Drawable) this._flash, 0.1f, 0.0f);
          tweenAlpha2.Color = Color.White;
          tweenAlpha2.method = FlappyBird.Tweener.Tweener.Method.EaseOut;
        });
        ta = TweenAlpha.Begin((Drawable) this._gameOver, 0.2f, 0.0f);
        ta.delay = 0.2f;
        TweenAlpha tweenAlpha3 = ta;
        tweenAlpha3.onFinished = tweenAlpha3.onFinished + (FlappyBird.Tweener.Tweener.OnFinished) (param0_1 =>
        {
          this._drawables.Remove((Drawable) this._scoreLabel);
          ta = TweenAlpha.Begin((Drawable) this._gameOver, 0.2f, 1f);
          ta.Color = Color.White;
          ta.method = FlappyBird.Tweener.Tweener.Method.EaseOut;
          ta.delay = 0.2f;
          TweenAlpha tweenAlpha4 = ta;
          tweenAlpha4.onFinished = tweenAlpha4.onFinished + (FlappyBird.Tweener.Tweener.OnFinished) (param0_2 => { });
        });
        TweenPosition tp = TweenPosition.Begin((Drawable) this._gameOver, 0.1f, this._gameOver.Position - new Vector2(0.0f, 20f));
        tp.method = FlappyBird.Tweener.Tweener.Method.EaseOut;
        tp.delay = 0.6f;
        TweenPosition tweenPosition1 = tp;
        tweenPosition1.onFinished = tweenPosition1.onFinished + (FlappyBird.Tweener.Tweener.OnFinished) (param0_6 =>
        {
          tp = TweenPosition.Begin((Drawable) this._gameOver, 0.1f, this._gameOver.Position + new Vector2(0.0f, 20f));
          tp.method = FlappyBird.Tweener.Tweener.Method.EaseOut;
          tp.delay = 0.0f;
          TweenPosition tweenPosition3 = tp;
          tweenPosition3.onFinished = tweenPosition3.onFinished + (FlappyBird.Tweener.Tweener.OnFinished) (param0_7 =>
          {
            tp = TweenPosition.Begin((Drawable) this._result, 0.3f, this._result.Position);
            tp.to = this._result.Position;
            tp.from = this._result.Position + new Vector2(0.0f, 400f);
            this._result.Position = tp.from;
            tp.method = FlappyBird.Tweener.Tweener.Method.EaseOut;
            tp.delay = 0.3f;
            TweenPosition tweenPosition4 = tp;
            tweenPosition4.onFinished = tweenPosition4.onFinished + (FlappyBird.Tweener.Tweener.OnFinished) (param0_4 => { });
            ta = TweenAlpha.Begin((Drawable) this._result, 0.3f, 1f);
            ta.Color = Color.White;
            ta.method = FlappyBird.Tweener.Tweener.Method.EaseOut;
            ta.delay = 0.3f;
            TweenAlpha tweenAlpha10 = ta;
            tweenAlpha10.onFinished = tweenAlpha10.onFinished + (FlappyBird.Tweener.Tweener.OnFinished) (param0_5 =>
            {
              this._drawables.Add((Drawable) new Font(Font.eAlignment.RIGHT, this.Content.Load<SpriteFont>("tinybox"))
              {
                Text = this._score.ToString(),
                Position = new Vector2(393f, 355f),
                Scale = 0.6f
              });
              int bestScore = 0;
              if (this.settings.Contains("best"))
                bestScore = (int) this.settings["best"];
              if (this._score > bestScore)
              {
                Sprite sprite = SpriteManager.Create("new");
                sprite.Position = new Vector2(300f, 385f);
                sprite.Scale = 1.7f;
                this._drawables.Add((Drawable) sprite);
                bestScore = this._score;
                this.settings["best"] = (object) bestScore;
              }
              this._drawables.Add((Drawable) new Font(Font.eAlignment.RIGHT, this.Content.Load<SpriteFont>("tinybox"))
              {
                Text = bestScore.ToString(),
                Position = new Vector2(393f, 425f),
                Scale = 0.6f
              });
              if (this._score >= 10)
              {
                string str = "bronze";
                if (this._score >= 20)
                  str = "silver";
                else if (this._score >= 30)
                  str = "gold";
                else if (this._score >= 40)
                  str = "platine";
                Sprite sprite = SpriteManager.Create(str + "medal");
                sprite.Position = new Vector2(130f, 386f);
                sprite.Scale = 1.7f;
                this._drawables.Add((Drawable) sprite);
              }
              Button button3 = new Button("play")
              {
                UseSoundInstance = true
              };
              button3.Position = new Vector2(VirtualView.Left + 130f, (float) (800.0 - (double) this._ground.Ground1.H * (double) this._ground.Ground1.Scale - (double) button3.Height / 2.0 + 14.0));
              button3.Scale = 1.7f;
              button3.onClick += (Action) (() =>
              {
                TweenAlpha tweenAlpha7 = TweenAlpha.Begin((Drawable) this._darkener, 0.4f, 1f);
                tweenAlpha7.Color = Color.White;
                tweenAlpha7.method = FlappyBird.Tweener.Tweener.Method.EaseOut;
                TweenAlpha tweenAlpha8 = tweenAlpha7;
                tweenAlpha8.onFinished = tweenAlpha8.onFinished + (FlappyBird.Tweener.Tweener.OnFinished) (param0 =>
                {
                  this._drawables.Clear();
                  this._pipes.Clear();
                  this._dead = false;
                  this._inGame = false;
                  this._gameBird.Enabled = true;
                  this._ground.Enabled = true;
                  this._score = 0;
                  this.InitializeGame();
                });
              });
              this._drawables.Add((Drawable) button3);
              Button button4 = new Button("rank");
              button4.Position = new Vector2(VirtualView.Right - 130f, (float) (800.0 - (double) this._ground.Ground1.H * (double) this._ground.Ground1.Scale - (double) button4.Height / 2.0 + 14.0));
              button4.Scale = 1.7f;
              button4.onClick += (Action) (() =>
              {
                bestScore = 0;
                if (this.settings.Contains("best"))
                  bestScore = (int) this.settings["best"];
              });
              this._drawables.Add((Drawable) button4);
            });
          });
        });
        if (!Game.SOUND_ENABLED)
          return;
        Game.SFXHit.Play();
      }

      protected override void Draw(GameTime gameTime)
      {
        this.GraphicsDevice.Clear(Color.CornflowerBlue);
        this.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.NonPremultiplied, SamplerState.PointClamp, DepthStencilState.Default, RasterizerState.CullNone, null, VirtualView.Transform);
        if (Game.IS_NIGHT)
          VirtualView.DrawTiled(this._nightbackground, this.spriteBatch, true);
        else
          VirtualView.DrawTiled(this._daybackground, this.spriteBatch, true);
        foreach (Drawable pipe in this._pipes)
          pipe.Draw(this.spriteBatch);
        foreach (Drawable drawable in this._drawables)
          drawable.Draw(this.spriteBatch);
        this._ground.Draw(this.spriteBatch);
        this._darkener.Draw(this.spriteBatch);
        this._flash.Draw(this.spriteBatch);
        if (!this.pubState && (!this._inGame || this._score >= 30) && this.textureSomaAd != null)
          this.spriteBatch.Draw(this.textureSomaAd, new Rectangle(0, 0, this.GraphicsDevice.PresentationParameters.BackBufferWidth, 80 /*0x50*/), Color.White);
        this.spriteBatch.End();
        base.Draw(gameTime);
      }
    }
}
