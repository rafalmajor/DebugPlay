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
                // Nie zabijaj procesu od razu — przerwij pętlę.
                e.Cancel = true;
                cts.Cancel();
            };

            Console.WriteLine("DebugLoop (.NET 8) — wpisz 'help' aby zobaczyć komendy. Ctrl+C lub 'exit' aby zakończyć.");

            while (!cts.IsCancellationRequested)
            {
                Console.Write("> ");

                var line = await ReadLineUntilCanceledAsync(cts.Token);
                if (line is null) // przerwane Ctrl+C albo EOF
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
                    // W trybie Debug pokaż pełny stack trace do ćwiczeń.
                    Console.WriteLine(ex);
#endif
                }
            }

            Console.WriteLine("Do zobaczenia!");
        }

        // --- Funkcje pomocnicze ---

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
            Dostępne komendy:
              help | h           - pokaż pomoc
              echo <tekst>       - wypisz podany tekst
              time               - pokaż aktualny czas (UTC)
              sum <a> <b> ...    - policz sumę liczb całkowitych
              result             - pokaż aktualną wartość globalnej zmiennej result
              err                - celowo zgłoś wyjątek (do ćwiczeń)
              exit | quit | q    - zakończ program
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
                    // --- START: wątek drukujący "Test" ---
                    var printer = new TestPrinter(TimeSpan.FromSeconds(1)); // co sekundę
                    printer.Start(ct);
                    // --- END: wątek drukujący "Test" ---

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
                    // Celowy wyjątek do ćwiczeń debugowania
                    throw new InvalidOperationException("To jest kontrolowany wyjątek dla ćwiczeń debugowania.");
                case "debugger":
                    Debugger.Break();
                    break;

                default:
                    Console.WriteLine($"Nieznane polecenie: {cmd}. Napisz 'help'.");
                    break;
            }

            await Task.CompletedTask;
            return false;
        }

        static async Task<string?> ReadLineUntilCanceledAsync(CancellationToken ct)
        {
            // ReadLineAsync nie wspiera tokena — łączymy z TaskCompletionSource,
            // aby móc zakończyć oczekiwanie na Ctrl+C.
            var readTask = Console.In.ReadLineAsync();

            if (readTask.IsCompleted)
                return await readTask;

            var tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            using var reg = ct.Register(() => tcs.TrySetResult(true));

            var completed = await Task.WhenAny(readTask, tcs.Task);

            if (completed == readTask)
                return await readTask;   // wczytana linia
            else
                return null;             // anulowano (Ctrl+C)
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
