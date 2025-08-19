using System;

class Character
{
    public string Name { get; set; }
    public int Health { get; set; }
    public int AttackPower { get; set; }
    private Random random = new Random();

    public Character(string name, int health, int attackPower)
    {
        Name = name;
        Health = health;
        AttackPower = attackPower;
    }

    public void Attack(Character opponent)
    {
        // 20% chance of a critical hit (double damage)
        bool isCritical = random.Next(1, 101) <= 20;
        int damage = isCritical ? AttackPower * 2 : AttackPower;

        Console.WriteLine($"{Name} attacks {opponent.Name} for {damage} damage{(isCritical ? " (CRITICAL!)" : "")}!");
        opponent.Health -= damage;

        if (opponent.Health <= 0)
        {
            Console.WriteLine($"{opponent.Name} has been defeated!");
        }
        else
        {
            Console.WriteLine($"{opponent.Name} now has {opponent.Health} health left.");
        }
    }

    public bool IsAlive()
    {
        return Health > 0;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Character hero = new Character("Shivaay", 100, 15);
        Character villain = new Character("Dark Knight", 120, 12);

        Console.WriteLine("⚔️ Battle Start! ⚔️");

        while (hero.IsAlive() && villain.IsAlive())
        {
            hero.Attack(villain);
            if (!villain.IsAlive()) break;

            villain.Attack(hero);
            Console.WriteLine();
        }

        Console.WriteLine(hero.IsAlive() ? $"{hero.Name} wins! 🎉" : $"{villain.Name} wins! 💀");
    }
}
