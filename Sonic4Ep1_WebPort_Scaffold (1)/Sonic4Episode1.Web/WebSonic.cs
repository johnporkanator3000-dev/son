namespace Sonic4Episode1.Web
{
    /// <summary>The decompiled game, but loading .xnb assets from the in-memory file store.</summary>
    public class WebSonic : Sonic4Ep1
    {
        public WebSonic()
        {
            Content = new WebContentManager(Services, "Content");
        }
    }
}
