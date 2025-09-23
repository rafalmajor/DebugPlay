using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniGameLib
{
    public class Game
    {
        private List<Ship> ships;
        private static int _round = 1;
        private static Ship _currentAttacker;

        public static Ship CurrentAttacker 
        { 
            get => _currentAttacker;
            set => _currentAttacker = value;
        }

        public static int Round
        {
            get => _round;
            set => _round = value;
        }

        public Game()
        {
            // --- Inicjalizacja gry ---
            this.ships = new List<Ship>
            {
                new Ship("Orion"),
                new Ship("Grom"),
                new Ship("Leviathan")
            };
        }

        public async Task PlayAsync()
        {
            Round = 1; // Reset the static round counter
            CurrentAttacker = null; // Reset the global attacker

            Console.WriteLine("=== Bitwa statków (CLI, .NET 8) ===");
            Console.WriteLine("Każdy statek ma 30 HP i dwie metody ataku: 5 lub 10 obrażeń (wybór losowy).");
            Console.WriteLine("Statki atakują po kolei, wybierając losowo żywy cel.\n");

            // --- Pętla główna ---
            while (this.ships.Count(s => s.IsAlive) > 1)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine($"\n--- Runda {Round} ---");
                Console.ResetColor();

                foreach (var attacker in this.ships)
                {
                    CurrentAttacker = attacker;
                    if (!attacker.IsAlive) continue;

                    // Wybierz losowy cel inny niż atakujący i wciąż żywy
                    var possibleTargets = this.ships.Where(s => s.IsAlive && !ReferenceEquals(s, attacker)).ToList();
                    if (possibleTargets.Count == 0) break;

                    var target = possibleTargets[Random.Shared.Next(possibleTargets.Count)];

                    attacker.Attack(target);

                    if (!target.IsAlive)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                        Console.WriteLine($"*** {target.Name} został zatopiony! ***");
                        Console.ResetColor();
                    }

                    // (Opcjonalnie) mała pauza dla czytelności
                    await Task.Delay(300);
                }

                Round++;
            }

            // --- Wynik ---
            var winner = ships.FirstOrDefault(s => s.IsAlive);
            if (winner is not null)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\nZwycięzca: {winner.Name} (pozostało {winner.Hp} HP)");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\nRemis? Wygląda na to, że wszystkie statki poszły na dno.");
                Console.ResetColor();
            }
        }
    }
}
