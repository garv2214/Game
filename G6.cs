using System;

class Character
{
    public string Name { get; }
    public int Level { get; private set; }
    public int Health { get; private set; }
    public int AttackPower { get; private set; }
    public int Gold { get; private set; }
    public int Experience { get; private set; }

    private int xpToNextLevel;
    private Random random = new Random();

    public Character(string name)
    {
        Name = name;
        Level = 1;
        Health = 100;
        AttackPower = 10;
        Gold = 50;
        Experience = 0;
        xpToNextLevel = 50;
    }

    public void Attack(Character opponent)
    {
        bool critical = random.Next(1, 101) <= 15; // 15% chance
        int damage = critical ? AttackPower * 2 : AttackPower;

        Console.WriteLine($"{Name} attacks {opponent.Name} for {damage} damage{(critical ? " (CRITICAL!)" : "")}!");
        opponent.Health -= damage;

        if (opponent.Health < 0) opponent.Health = 0;
        Console.WriteLine($"{opponent.Name} has {opponent.Health} HP left.");
    }

    public bool IsAlive() => Health > 0;

    public void Heal()
    {
        Health += 20;
        Console.WriteLine($"{Name} heals 20 HP! Now at {Health} HP.");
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

    public void GainGold(int amount)
    {
        Gold += amount;
        Console.WriteLine($"{Name} gains {amount} gold! (Total: {Gold})");
    }

    public bool SpendGold(int amount)
    {
        if (Gold >= amount)
        {
            Gold -= amount;
            return true;
        }
        else
        {
            Console.WriteLine("Not enough gold!");
            return false;
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Character hero = new Character("Shivaay");
        Random random = new Random();

        Console.WriteLine($"🌟 Welcome, {hero.Name}! Your journey begins...\n");

        bool playing = true;
        while (playing)
        {
            Console.WriteLine("\n=== Main Menu ===");
            Console.WriteLine("1. Battle");
            Console.WriteLine("2. Shop");
            Console.WriteLine("3. View Stats");
            Console.WriteLine("4. Exit");
            Console.Write("Choose an option: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    // Create random enemy
                    Character enemy = new Character("Goblin")
                    {
                        // Override default values
                        Health = random.Next(50, 101),
                        AttackPower = random.Next(5, 15)
                    };

                    Console.WriteLine($"\n⚔️ A wild {enemy.Name} appears! (HP: {enemy.Health}, ATK: {enemy.AttackPower})");

                    // Battle loop
                    while (hero.IsAlive() && enemy.IsAlive())
                    {
                        hero.Attack(enemy);
                        if (!enemy.IsAlive()) break;
                        enemy.Attack(hero);
                        Console.WriteLine();
                    }

                    if (hero.IsAlive())
                    {
                        Console.WriteLine($"🎉 {hero.Name} defeated the {enemy.Name}!");
                        hero.GainXP(40);
                        hero.GainGold(20);
                    }
                    else
                    {
                        Console.WriteLine($"💀 {hero.Name} has fallen... Game Over.");
                        playing = false;
                    }
                    break;

                case "2":
                    Console.WriteLine("\n=== Shop ===");
                    Console.WriteLine("1. Heal (20 Gold)");
                    Console.WriteLine("2. Upgrade Attack (+5, 40 Gold)");
                    Console.WriteLine("3. Back");
                    Console.Write("Choose: ");
                    string shopChoice = Console.ReadLine();

                    if (shopChoice == "1" && hero.SpendGold(20))
                        hero.Heal();
                    else if (shopChoice == "2" && hero.SpendGold(40))
                    {
                        hero.GainXP(0); // just to show scaling
                        Console.WriteLine($"{hero.Name} upgrades attack by +5!");
                    }
                    break;

                case "3":
                    Console.WriteLine($"\n📊 Stats → {hero.Name}");
                    Console.WriteLine($"Level: {hero.Level}");
                    Console.WriteLine($"HP: {hero.Health}");
                    Console.WriteLine($"Attack: {hero.AttackPower}");
                    Console.WriteLine($"XP: {hero.Experience}");
                    Console.WriteLine($"Gold: {hero.Gold}");
                    break;

                case "4":
                    playing = false;
                    Console.WriteLine("👋 Thanks for playing!");
                    break;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }
}
