using System.IO;

namespace Sonic4Episode1.Web
{
    /// <summary>Replacement for XNA's TitleContainer: serves files from WebFileStore instead of disk/HTTP.</summary>
    public static class WebTitleContainer
    {
        public static Stream OpenStream(string name)
        {
            if (WebFileStore.TryGet(name, out var data))
                return new MemoryStream(data, writable: false);
            throw new FileNotFoundException("Game file not loaded: " + name);
        }
    }
}
