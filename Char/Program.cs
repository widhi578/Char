using System;

namespace CharDemo
{
    // super - superan
    class Character
    {
        public string Name { get; set; }
        public int Energy { get; protected set; }

        public Character(string name, int energy = 100)
        {
            Name = name;
            Energy = energy;
        }

        public virtual void Attack(Character target)
        {
            Console.WriteLine($"{Name} attacks {target.Name}.");
        }

        public virtual void TakeDamage(int amount)
        {
            Console.WriteLine($"{Name} was hit.");
        }
    }

    // sub
    class Gojo : Character
    {
        public bool HasInfinity { get; set; }

        public Gojo() : base("Gojo", 150)
        {
            HasInfinity = true;
        }

        public override void Attack(Character target)
        {
            Console.WriteLine($"{Name} uses a strong attack on {target.Name}.");
        }
    }

    class Program
    {
        static void Main()
        {
            var gojo = new Gojo();
            var enemy = new Character("Enemy", 80);

            Console.WriteLine($"{gojo.Name} - Energy: {gojo.Energy}, Infinity: {gojo.HasInfinity}");
            gojo.Attack(enemy);
            Console.WriteLine($"{enemy.Name} - Energy: {enemy.Energy}");
        }
    }
}