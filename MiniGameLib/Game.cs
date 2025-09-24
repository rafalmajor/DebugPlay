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
        private Ship _currentAttacker;

        public Ship CurrentAttacker 
        { 
            get => _currentAttacker;
            set => _currentAttacker = value;
        }


        public Game()
        {
            // --- Game initialization ---
            this.ships = new List<Ship>
            {
                new Ship("Orion"),
                new Ship("Grom"),
                new Ship("Leviathan")
            };
        }

        public async Task PlayAsync()
        {
            int round = 1; // Reset the static round counter
            CurrentAttacker = null; // Reset the global attacker

            Console.WriteLine("=== Ship Battle (CLI, .NET 8) ===");
            Console.WriteLine("Each ship has 30 HP and two attack methods: 5 or 10 damage (random choice).");
            Console.WriteLine("Ships attack in turn, randomly selecting a living target.\n");

            // --- Main loop ---
            while (this.ships.Count(s => s.IsAlive) > 1)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine($"\n--- Round {round} ---");
                Console.ResetColor();

                foreach (var attacker in this.ships)
                {
                    CurrentAttacker = attacker;
                    if (!attacker.IsAlive) continue;

                    // Select a random target other than the attacker and still alive
                    var possibleTargets = this.ships.Where(s => s.IsAlive && !ReferenceEquals(s, attacker)).ToList();
                    if (possibleTargets.Count == 0) break;

                    var target = possibleTargets[Random.Shared.Next(possibleTargets.Count)];

                    attacker.Attack(target);

                    if (!target.IsAlive)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                        Console.WriteLine($"*** {target.Name} has been sunk! ***");
                        Console.ResetColor();
                    }

                    // (Optional) small pause for readability
                    await Task.Delay(300);
                }

                round++;
            }

            // --- Result ---
            var winner = ships.FirstOrDefault(s => s.IsAlive);
            if (winner is not null)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\nWinner: {winner.Name} ({winner.Hp} HP remaining)");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\nDraw? It looks like all ships went down.");
                Console.ResetColor();
            }
        }
    }
}
