// The decompiled game code calls TitleContainer.OpenStream(...) and `new Thread(...)` directly.
// These global aliases redirect those two names to browser-friendly shims (a C# alias wins over a
// "using Namespace;" import), so the shared game code does not need to be edited.
global using TitleContainer = Sonic4Episode1.Web.WebTitleContainer;
global using Thread = Sonic4Episode1.Web.WebThread;
