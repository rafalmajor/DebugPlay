using DebugPlay;
using MiniGameLib;
using System.Diagnostics;
using System.Text;

namespace DebugPlay
{    
    public class Program
    {
        // Global result variable
        public static IntWrapper result = new IntWrapper(0);

        static async Task Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            using var cts = new CancellationTokenSource();
            Console.CancelKeyPress += (_, e) =>
            {
                // Don't kill the process immediately — interrupt the loop.
                e.Cancel = true;
                cts.Cancel();
            };

            Console.WriteLine("DebugLoop (.NET 8) — type 'help' to see commands. Ctrl+C or 'exit' to quit.");

            while (!cts.IsCancellationRequested)
            {
                Console.Write("> ");

                var line = await ReadLineUntilCanceledAsync(cts.Token);
                if (line is null) // interrupted by Ctrl+C or EOF
                    break;

                line = line.Trim();
                if (line.Length == 0)
                    continue;

                try
                {
                    var shouldExit = await ExecuteCommandAsync(line, cts.Token);
                    if (shouldExit)
                        break;
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"[ERR] {ex.GetType().Name}: {ex.Message}");
                    Console.ResetColor();

#if DEBUG
                    // In Debug mode, show full stack trace for exercises.
                    Console.WriteLine(ex);
#endif
                }
            }

            Console.WriteLine("See you later!");
        }

        // --- Helper functions ---

        static async Task<bool> ExecuteCommandAsync(string input, CancellationToken ct)
        {
            var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var cmd = parts[0].ToLowerInvariant();
            var args = parts.Skip(1).ToArray();

            switch (cmd)
            {
                case "exit":
                case "quit":
                case "q":
                    return true;

                case "help":
                case "h":
                    Console.WriteLine("""
            Available commands:
              help | h           - show help
              echo <text>        - print the given text
              time               - show current time (UTC)
              sum <a> <b> ...    - calculate sum of integers
              result             - show current value of global result variable
              err                - intentionally throw exception (for exercises)
              exit | quit | q    - quit program
            """);
                    break;

                case "echo":
                    Console.WriteLine(args.Length > 0 ? string.Join(' ', args) : string.Empty);
                    break;

                case "time":
                    Console.WriteLine(DateTimeOffset.UtcNow.ToString("u")); // 2025-09-19 05:03:34Z
                    break;

                case "result":
                    Console.WriteLine($"Global result value: {result.Value}");
                    break;

                case "thread":
                    // --- START: thread printing "Test" ---
                    var printer = new TestPrinter(TimeSpan.FromSeconds(1)); // every second
                    printer.Start(ct);
                    // --- END: thread printing "Test" ---

                    break;
                case "loop":
                    int end = 10000;
                    result.Value = 0; // Reset the global result

                    for (int i = 0; i < end; i++)
                    {
                        result.Value += i;
                    }

                    Console.WriteLine($"Result: {result.Value}");
                    Console.WriteLine(DateTimeOffset.UtcNow.ToString("u"));

                    break;
                case "game":
                    var game = new Game();
                    await game.PlayAsync();
                    break;
                case "err":
                    // Intentional exception for debugging exercises
                    throw new InvalidOperationException("This is a controlled exception for debugging exercises.");
                case "debugger":
                    Debugger.Launch();
                    break;

                default:
                    Console.WriteLine($"Unknown command: {cmd}. Type 'help'.");
                    break;
            }

            await Task.CompletedTask;
            return false;
        }

        static async Task<string?> ReadLineUntilCanceledAsync(CancellationToken ct)
        {
            // ReadLineAsync doesn't support token — combine with TaskCompletionSource,
            // to be able to terminate waiting on Ctrl+C.
            var readTask = Console.In.ReadLineAsync();

            if (readTask.IsCompleted)
                return await readTask;

            var tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            using var reg = ct.Register(() => tcs.TrySetResult(true));

            var completed = await Task.WhenAny(readTask, tcs.Task);

            if (completed == readTask)
                return await readTask;   // read line
            else
                return null;             // canceled (Ctrl+C)
        }

        public static void Add(IntWrapper result, int value)
        {
            result.Value += value;
        }

    }

    // Simple reference type wrapper for int
    public class IntWrapper
    {
        public int Value { get; set; }
        
        public IntWrapper(int value)
        {
            Value = value;
        }
    }
}
