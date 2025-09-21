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
            _interval = interval ?? TimeSpan.FromSeconds(1); // domyślnie co 1s
        }

        public void Start(CancellationToken token)
        {
            if (_thread != null)
                throw new InvalidOperationException("TestPrinter już został uruchomiony.");

            _thread = new Thread(() => Run(token))
            {
                IsBackground = true, // proces nie będzie blokowany przy wyjściu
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
                    // Widoczne oznaczenie, że to linia z wątku w tle
                    Console.ForegroundColor = ConsoleColor.DarkCyan;
                    Console.WriteLine("[BG] Test");
                    Console.ResetColor();

                    // Czekaj z możliwością przerwania przez token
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
