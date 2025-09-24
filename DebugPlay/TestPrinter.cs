using System;
using System.Threading;

namespace DebugPlay
{

    public sealed class TestPrinter
    {
        private Thread? _thread;
        private readonly TimeSpan _interval;

        public TestPrinter(TimeSpan? interval = null)
        {
            _interval = interval ?? TimeSpan.FromSeconds(1); // default every 1s
        }

        public void Start(CancellationToken token)
        {
            if (_thread != null)
                throw new InvalidOperationException("TestPrinter has already been started.");

            _thread = new Thread(() => Run(token))
            {
                IsBackground = true, // process won't be blocked on exit
                Name = "TestPrinter"
            };
            _thread.Start();
        }

        private void Run(CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested)
                {
                    // Visible indication that this is a line from background thread
                    Console.ForegroundColor = ConsoleColor.DarkCyan;
                    Console.WriteLine("[BG] Test");
                    Console.ResetColor();

                    // Wait with possibility of interruption by token
                    if (token.WaitHandle.WaitOne(_interval))
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[BG ERR] {ex.GetType().Name}: {ex.Message}");
                Console.ResetColor();
            }
        }

        public void Join()
        {
            _thread?.Join();
        }
    }

}
