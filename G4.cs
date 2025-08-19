using System;

class Character
{
    public string Name { get; set; }
    public int Level { get; private set; }
    public int Experience { get; private set; }
    public int Health { get; private set; }
    public int AttackPower { get; private set; }

    private int xpToNextLevel;

    public Character(string name)
    {
        Name = name;
        Level = 1;
        Experience = 0;
        Health = 100;
        AttackPower = 10;
        xpToNextLevel = 50; // XP needed to reach next level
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
        xpToNextLevel += 25; // each level requires more XP
        Health += 20;
        AttackPower += 5;

        Console.WriteLine($"⚡ {Name} leveled up! Now Level {Level}");
        Console.WriteLine($"Stats → Health: {Health}, Attack: {AttackPower}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Character hero = new Character("Shivaay");

        Console.WriteLine($"🌟 {hero.Name} enters the world at Level {hero.Level}!");
        Console.WriteLine();

        // Simulate battles giving XP
        hero.GainXP(30);  // not enough to level up
        hero.GainXP(25);  // should cause level up
        hero.GainXP(100); // multiple level ups in one go
    }
}
