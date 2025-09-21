namespace MiniGameLib
{

    internal sealed class Ship
    {
        public string Name { get; }
        public int Hp { get; private set; } = 30;
        public bool IsAlive => Hp > 0;

        public Ship(string name) => Name = name;

        /// <summary>
        /// Wybiera losową metodę ataku (5 lub 10) i zadaje obrażenia celowi.
        /// </summary>
        public void Attack(Ship target)
        {
            int damage = Random.Shared.Next(2) == 0 ? 5 : 10; // losowo 5 albo 10
                                                              // Informacja o ataku
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"{Name} atakuje {target.Name} (atak {(damage == 5 ? "lekki" : "silny")}, {damage} dmg)");
            Console.ResetColor();

            target.TakeDamage(damage);
        }

        /// <summary>
        /// Otrzymanie obrażeń — HP nie spada poniżej zera, komunikat na konsolę.
        /// </summary>
        public void TakeDamage(int amount)
        {
            Hp = Math.Max(Hp - amount, 0);

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"{Name} oberwał za {amount} — pozostało {Hp} HP");
            Console.ResetColor();
        }
    }

}
