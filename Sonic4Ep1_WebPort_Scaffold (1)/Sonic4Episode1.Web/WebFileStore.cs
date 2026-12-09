using System;
using System.Collections.Generic;

namespace Sonic4Episode1.Web
{
    /// <summary>In-memory copy of the user's game files (the "Content/" folder), filled by the file picker.</summary>
    public static class WebFileStore
    {
        static readonly Dictionary<string, byte[]> files = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);

        public static int Count => files.Count;

        public static string Normalize(string path)
        {
            path = path.Replace('\\', '/');
            while (path.StartsWith("./")) path = path.Substring(2);
            return path.TrimStart('/');
        }

        public static void Add(string path, byte[] data) => files[Normalize(path)] = data;

        public static bool TryGet(string path, out byte[] data) => files.TryGetValue(Normalize(path), out data);
    }
}
