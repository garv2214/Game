susing System;

class Character
{
    // Properties (character stats)
    public string Name { get; set; }
    public int Health { get; set; }
    public int AttackPower { get; set; }

    // Constructor
    public Character(string name, int health, int attackPower)
    {
        Name = name;
        Health = health;
        AttackPower = attackPower;
    }

    // Method for attacking another character
    public void Attack(Character opponent)
    {
        Console.WriteLine($"{Name} attacks {opponent.Name} for {AttackPower} damage!");
        opponent.Health -= AttackPower;

        if (opponent.Health <= 0)
        {
            Console.WriteLine($"{opponent.Name} has been defeated!");
        }
        else
        {
            Console.WriteLine($"{opponent.Name} now has {opponent.Health} health left.");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Create two characters
        Character hero = new Character("Shivaay", 100, 20);
        Character villain = new Character("Dark Mage", 80, 15);

        Console.WriteLine("⚔️ Battle Start! ⚔️");
        Console.WriteLine($"{hero.Name} (HP: {hero.Health}) vs {villain.Name} (HP: {villain.Health})");

        // Simple turn-based battle
        hero.Attack(villain);
        villain.Attack(hero);
        hero.Attack(villain); // attack again
    }
}
