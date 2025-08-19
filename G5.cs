using System;

class Character
{
    public string Name { get; set; }
    public int Level { get; private set; }
    public int Health { get; private set; }
    public int AttackPower { get; private set; }
    public int Experience { get; private set; }

    private int xpToNextLevel;
    private Random random = new Random();

    public Character(string name)
    {
        Name = name;
        Level = 1;
        Health = 100;
        AttackPower = 10;
        Experience = 0;
        xpToNextLevel = 50;
    }

    public void Attack(Character opponent)
    {
        // 15% chance for critical hit
        bool critical = random.Next(1, 101) <= 15;
        int damage = critical ? AttackPower * 2 : AttackPower;

        Console.WriteLine($"{Name} attacks {opponent.Name} for {damage} damage{(critical ? " (CRITICAL!)" : "")}!");
        opponent.Health -= damage;

        if (opponent.Health < 0) opponent.Health = 0;
        Console.WriteLine($"{opponent.Name} has {opponent.Health} HP left.");
    }

    public bool IsAlive()
    {
        return Health > 0;
    }

    public void GainXP(int amount)
    {
        Console.WriteLine($"{Name} gains {amount} XP!");
        Experience += amount;

        while (Experience >= xpToNextLevel)
        {
            LevelUp();
        }
    }

    private void LevelUp()
    {
        Experience -= xpToNextLevel;
        Level++;
        xpToNextLevel += 30;
        Health += 30;
        AttackPower += 5;

        Console.WriteLine($"⚡ {Name} leveled up to {Level}!");
        Console.WriteLine($"Stats → HP: {Health}, Attack: {AttackPower}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Character hero = new Character("Shivaay");
        Character enemy = new Character("Dark Orc");

        Console.WriteLine($"🌟 {hero.Name} (Level {hero.Level}, HP {hero.Health}) vs {enemy.Name} (Level {enemy.Level}, HP {enemy.Health})");
        Console.WriteLine("⚔️ Battle begins!\n");

        while (hero.IsAlive() && enemy.IsAlive())
        {
            hero.Attack(enemy);
            if (!enemy.IsAlive()) break;

            enemy.Attack(hero);
            Console.WriteLine();
        }

        if (hero.IsAlive())
        {
            Console.WriteLine($"🎉 {hero.Name} wins!");
            hero.GainXP(60); // reward for winning
        }
        else
        {
            Console.WriteLine($"💀 {enemy.Name} wins!");
        }
    }
}
