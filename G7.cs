using System;

class Character
{
    public string Name { get; }
    public int Level { get; private set; }
    public int Health { get; private set; }
    public int AttackPower { get; private set; }
    public int Experience { get; private set; }
    public int Gold { get; private set; }

    private int xpToNextLevel;
    private Random random = new Random();

    public Character(string name)
    {
        Name = name;
        Level = 1;
        Health = 100;
        AttackPower = 10;
        Experience = 0;
        Gold = 50;
        xpToNextLevel = 50;
    }

    public void Attack(Character opponent)
    {
        bool critical = random.Next(1, 101) <= 20; // 20% critical hit chance
        int damage = critical ? AttackPower * 2 : AttackPower;

        Console.WriteLine($"{Name} attacks {opponent.Name} for {damage} damage{(critical ? " (CRITICAL!)" : "")}!");
        opponent.Health -= damage;

        if (opponent.Health < 0) opponent.Health = 0;
        Console.WriteLine($"{opponent.Name} has {opponent.Health} HP left.");
    }

    public bool IsAlive() => Health > 0;

    public void Heal(int amount)
    {
        Health += amount;
        Console.WriteLine($"{Name} heals {amount} HP. Now at {Health} HP.");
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
        Health += 40;
        AttackPower += 5;

        Console.WriteLine($"⚡ {Name} leveled up! Now Level {Level}");
        Console.WriteLine($"Stats → HP: {Health}, Attack: {AttackPower}");
    }

    public void GainGold(int amount)
    {
        Gold += amount;
        Console.WriteLine($"{Name} gains {amount} gold! (Total: {Gold})");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Character hero = new Character("Shivaay");
        Random random = new Random();

        Console.WriteLine($"🌟 Welcome {hero.Name}, brave warrior! Survive as many waves as you can!\n");

        int wave = 1;

        while (hero.IsAlive())
        {
            Console.WriteLine($"\n🌊 Wave {wave} begins!");

            // Enemy stats scale with wave
            int enemyHP = random.Next(40 + wave * 5, 80 + wave * 10);
            int enemyATK = random.Next(5 + wave, 10 + wave * 2);
            Character enemy = new Character($"Enemy Wave {wave}")
            {
                // override defaults
                Health = enemyHP,
                AttackPower = enemyATK
            };

            Console.WriteLine($"⚔️ {enemy.Name} appears! (HP: {enemy.Health}, ATK: {enemy.AttackPower})\n");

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
                Console.WriteLine($"🎉 {hero.Name} defeated {enemy.Name}!");
                hero.GainXP(30 + wave * 10);
                hero.GainGold(20 + wave * 5);

                // Small heal after each wave
                hero.Heal(15);

                wave++;
            }
            else
            {
                Console.WriteLine($"💀 {hero.Name} was defeated on Wave {wave}!");
                break;
            }
        }

        Console.WriteLine($"\n🏆 Final Result → Survived until Wave {wave}");
    }
}
