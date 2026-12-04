// Decompiled with JetBrains decompiler
// Type: FlappyBird.SpriteManager
// Assembly: FlappyBird, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D5EDC556-1971-420F-9EEF-42EFB211B7FE
// Assembly location: C:\Users\zakga\Desktop\FB\FlappyBird.dll

using System.Collections.Generic;
using System.Xml.Linq;

namespace FlappyBird
{

    public static class SpriteManager
    {
      private static Dictionary<string, Sprite> _sprites;

      public static void Init()
      {
        SpriteManager._sprites = new Dictionary<string, Sprite>();
        foreach (XElement descendant in XDocument.Load(System.IO.Path.Combine(FlappyBird.Game.ContentRoot, "spritesheet_data.xml")).Document.Descendants(XName.Get("sprite")))
        {
          Sprite sprite = new Sprite();
          sprite.Name = descendant.Attribute(XName.Get("n")).Value.Replace(".png", "");
          sprite.X = int.Parse(descendant.Attribute(XName.Get("x")).Value);
          sprite.Y = int.Parse(descendant.Attribute(XName.Get("y")).Value);
          sprite.W = int.Parse(descendant.Attribute(XName.Get("w")).Value);
          sprite.H = int.Parse(descendant.Attribute(XName.Get("h")).Value);
          sprite.Init();
          SpriteManager._sprites.Add(sprite.Name, sprite);
        }
      }

      public static Sprite Create(string name) => SpriteManager._sprites[name].Clone();
    }
}
