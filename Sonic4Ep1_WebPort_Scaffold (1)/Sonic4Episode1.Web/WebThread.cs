using System.Threading;

namespace Sonic4Episode1.Web
{
    /// <summary>
    /// Browser WebAssembly (single-threaded) stand-in for System.Threading.Thread.
    /// The game only uses threads for boss-data loading and saving, so running the work
    /// synchronously inside Start() is acceptable.
    /// </summary>
    public sealed class WebThread
    {
        readonly ParameterizedThreadStart _param;
        readonly ThreadStart _plain;

        public WebThread(ThreadStart start) { _plain = start; }
        public WebThread(ParameterizedThreadStart start) { _param = start; }

        public bool IsAlive => false;
        public bool IsBackground { get; set; }

        public void Start() => Run(null);
        public void Start(object parameter) => Run(parameter);
        public void Join() { }
        public void Abort() { }

        void Run(object arg)
        {
            if (_param != null) _param(arg);
            else _plain?.Invoke();
        }

        public static WebThread CurrentThread { get; } = new WebThread((ThreadStart)(() => { }));

        public static void Sleep(int milliseconds) => System.Threading.Thread.Sleep(milliseconds);
    }
}
