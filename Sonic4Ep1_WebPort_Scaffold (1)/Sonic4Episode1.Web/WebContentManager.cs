using System;
using System.IO;
using Microsoft.Xna.Framework.Content;

namespace Sonic4Episode1.Web
{
    /// <summary>ContentManager that reads .xnb assets (fonts, music stubs) from WebFileStore.</summary>
    public class WebContentManager : ContentManager
    {
        public WebContentManager(IServiceProvider services, string rootDirectory) : base(services, rootDirectory) { }

        protected override Stream OpenStream(string assetName)
        {
            string[] candidates =
            {
                Path.Combine(RootDirectory, assetName) + ".xnb",
                Path.Combine(RootDirectory, assetName),
                assetName + ".xnb",
                assetName,
            };
            foreach (var c in candidates)
                if (WebFileStore.TryGet(c, out var data))
                    return new MemoryStream(data, writable: false);
            throw new ContentLoadException("Asset not found: " + assetName);
        }
    }
}
