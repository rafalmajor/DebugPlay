namespace MiniGameLib
{

    public sealed class Ship
    {
        public string Name { get; }
        public int Hp { get; private set; } = 300;
        public bool IsAlive => Hp > 0;

        public Ship(string name) => Name = name;

        /// <summary>
        /// Selects a random attack method (5 or 10 damage) and deals damage to the target.
        /// </summary>
        public void Attack(Ship target)
        {
            int damage = Random.Shared.Next(2) == 0 ? 5 : 10; // randomly 5 or 10
                                                              // Attack information
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"{Name} attacks {target.Name} ({(damage == 5 ? "light" : "heavy")} attack, {damage} dmg)");
            Console.ResetColor();

            target.TakeDamage(damage);
        }

        /// <summary>
        /// Takes damage — HP does not go below zero, displays message to console.
        /// </summary>
        public void TakeDamage(int amount)
        {
            Hp = Math.Max(Hp - amount, 0);

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"{Name} took {amount} damage — {Hp} HP remaining");
            Console.ResetColor();
        }
    }

}
