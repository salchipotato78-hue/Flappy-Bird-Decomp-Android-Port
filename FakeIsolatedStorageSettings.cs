using System.Collections.Generic;

namespace System.IO.IsolatedStorage
{
    public class IsolatedStorageSettings : Dictionary<string, object>
    {
        public static IsolatedStorageSettings ApplicationSettings { get; } = new IsolatedStorageSettings();
        public bool Contains(string key)
        {
            return this.ContainsKey(key);
        }

        public void Save()
        {
        }
    }
}