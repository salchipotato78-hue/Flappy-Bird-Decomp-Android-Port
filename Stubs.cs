// Stubs de las librerías de anuncios de Windows Phone (Microsoft.Advertising, SOMAWP7).
// No existen en Android; los anuncios quedan desactivados y el juego no los necesita.
using System;
using System.IO;
using Microsoft.Xna.Framework;

namespace Microsoft.Advertising
{
    public class AdErrorEventArgs : EventArgs
    {
        public string Message { get; set; }
    }
}

namespace Microsoft.Advertising.Mobile.Xna
{
    public class DrawableAd
    {
        public event EventHandler<Microsoft.Advertising.AdErrorEventArgs> ErrorOccurred;
        public event EventHandler AdRefreshed;
    }

    public class AdGameComponent : GameComponent
    {
        public static AdGameComponent Current { get; private set; }

        public static void Initialize(Game game, string appId)
        {
            if (Current == null)
                Current = new AdGameComponent(game);
        }

        public AdGameComponent(Game game) : base(game) { }

        public DrawableAd CreateAd(string adUnitId, Rectangle bounds, bool autoRefresh) => new DrawableAd();
    }
}

namespace SOMAWP7
{
    public class SomaAd
    {
        public int Adspace;
        public int Pub;
        public int AdSpaceHeight;
        public int AdSpaceWidth;
        public string Uri;
        public string Status;
        public string AdImageFileName;
        public bool ImageOK;
        public void GetAd() { }
    }
}

namespace System.IO.IsolatedStorage
{
    public class IsolatedStorageException : Exception
    {
        public IsolatedStorageException() { }
        public IsolatedStorageException(string message) : base(message) { }
    }

    public class IsolatedStorageFile : IDisposable
    {
        public static IsolatedStorageFile GetUserStoreForApplication() => new IsolatedStorageFile();
        public void Dispose() { }
    }

    public class IsolatedStorageFileStream : MemoryStream
    {
        public IsolatedStorageFileStream(string path, FileMode mode, IsolatedStorageFile file) { }
    }
}
