using System;
using System.IO;
using System.IO.Compression;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Widget;

namespace FlappyBird
{
    [Activity(
        Label = "Flappy Bird",
        MainLauncher = true,
        Icon = "@mipmap/icon",
        ScreenOrientation = ScreenOrientation.FullUser,
        Theme = "@android:style/Theme.NoTitleBar.Fullscreen",
        ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.KeyboardHidden | ConfigChanges.ScreenSize)]
    public class MainActivity : Microsoft.Xna.Framework.AndroidGameActivity
    {
        private const int RequestPickContent = 1001;
        private string _contentDir;

        protected override void OnCreate(Bundle bundle)
        {
            base.OnCreate(bundle);
            _contentDir = Path.Combine(FilesDir.AbsolutePath, "Content");
            if (IsValidContent(_contentDir))
                StartGame();
            else
                PickContent();
        }

        private static bool IsValidContent(string dir) =>
            File.Exists(Path.Combine(dir, "spritesheet_data.xml"));

        // Abre el selector de archivos del sistema para que el jugador elija su copia (zip o .xap).
        private void PickContent()
        {
            var intent = new Intent(Intent.ActionOpenDocument);
            intent.AddCategory(Intent.CategoryOpenable);
            intent.SetType("*/*");
            StartActivityForResult(intent, RequestPickContent);
        }

        protected override void OnActivityResult(int requestCode, Result resultCode, Intent data)
        {
            base.OnActivityResult(requestCode, resultCode, data);
            if (requestCode != RequestPickContent)
                return;

            if (resultCode != Result.Ok || data?.Data == null)
            {
                Finish(); // el jugador canceló: sin assets no hay juego
                return;
            }

            try
            {
                ImportContent(data.Data);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Import error: " + ex);
            }

            if (IsValidContent(_contentDir))
            {
                StartGame();
            }
            else
            {
                Toast.MakeText(this, "Ese archivo no contiene los assets de Flappy Bird. Elige otro.", ToastLength.Long).Show();
                PickContent();
            }
        }

        private void ImportContent(Android.Net.Uri uri)
        {
            string tmpZip = Path.Combine(CacheDir.AbsolutePath, "import.zip");
            using (var input = ContentResolver.OpenInputStream(uri))
            using (var output = File.Create(tmpZip))
            {
                input.CopyTo(output);
            }

            string tmpDir = Path.Combine(CacheDir.AbsolutePath, "import");
            if (Directory.Exists(tmpDir))
                Directory.Delete(tmpDir, true);
            ZipFile.ExtractToDirectory(tmpZip, tmpDir);

            string found = FindFile(tmpDir, "spritesheet_data.xml");
            if (found == null)
                return;

            if (Directory.Exists(_contentDir))
                Directory.Delete(_contentDir, true);
            CopyDirectory(Path.GetDirectoryName(found), _contentDir);

            Directory.Delete(tmpDir, true);
            File.Delete(tmpZip);
        }

        private static string FindFile(string dir, string name)
        {
            foreach (var f in Directory.GetFiles(dir, name, SearchOption.AllDirectories))
                return f;
            return null;
        }

        private static void CopyDirectory(string src, string dst)
        {
            Directory.CreateDirectory(dst);
            foreach (var f in Directory.GetFiles(src))
                File.Copy(f, Path.Combine(dst, Path.GetFileName(f)), true);
        }

        private void StartGame()
        {
            FlappyBird.Game.ContentRoot = _contentDir;
            var g = new FlappyBird.Game();
            SetContentView((Android.Views.View) g.Services.GetService(typeof(Android.Views.View)));
            g.Run();
        }
    }
}
