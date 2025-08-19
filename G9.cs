using System;
using System.Collections.Generic;
using System.Threading;

class Spell
{
    public string Mantra { get; }
    public string Mudra { get; }
    public int MeditationTime { get; }
    public string Effect { get; }
    public int Power { get; }

    public Spell(string mantra, string mudra, int meditationTime, string effect, int power)
    {
        Mantra = mantra;
        Mudra = mudra;
        MeditationTime = meditationTime;
        Effect = effect;
        Power = power;
    }

    public void Cast(Character caster, Character target)
    {
        Console.WriteLine($"\n🕉 {caster.Name} chants {Mantra} and performs {Mudra}...");
        Console.WriteLine($"🧘 Meditation for {MeditationTime} seconds...");

        for (int i = 0; i < MeditationTime; i++)
        {
            Console.Write(".");
            Thread.Sleep(500);
        }

        Console.WriteLine($"\n✨ {Effect}! Deals {Power} damage to {target.Name}!");
        target.TakeDamage(Power);
    }
}

class Character
{
    public string Name { get; }
    public int Health { get; private set; }
    public bool IsAlive => Health > 0;

    public Character(string name, int health)
    {
        Name = name;
        Health = health;
    }

    public void TakeDamage(int amount)
    {
        Health -= amount;
        if (Health < 0) Health = 0;
        Console.WriteLine($"💥 {Name} takes {amount} damage! (HP left: {Health})");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Player and enemy
        Character player = new Character("Shivaay", 120);
        Character enemy = new Character("Asura", 100);

        // Spellbook
        List<Spell> spellBook = new List<Spell>()
        {
            new Spell("Agni-Mantra", "Fire-Mudra", 2, "Unleashes Fireball", 35),
            new Spell("Jal-Mantra", "Water-Mudra", 3, "Healing Rain (self-heal)", -25),
            new Spell("Vayu-Mantra", "Wind-Mudra", 1, "Wind Slash", 20),
            new Spell("Vajra-Mantra", "Lightning-Mudra", 4, "Thunder Strike", 50)
        };

        Console.WriteLine("⚔️ Battle Begins: Shivaay vs Asura ⚔️\n");

        Random rng = new Random();

        while (player.IsAlive && enemy.IsAlive)
        {
            // Player turn
            Console.WriteLine("\nChoose your spell:");
            for (int i = 0; i < spellBook.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {spellBook[i].Mantra} + {spellBook[i].Mudra} → {spellBook[i].Effect} (Power {spellBook[i].Power})");
            }

            Console.Write("Enter choice: ");
            if (int.TryParse(Console.ReadLine(), out int choice) && choice > 0 && choice <= spellBook.Count)
            {
                Spell selected = spellBook[choice - 1];

                if (selected.Power < 0)
                {
                    // Healing spell
                    Console.WriteLine($"\n🌊 {selected.Effect}! Restores {Math.Abs(selected.Power)} HP.");
                    player.TakeDamage(selected.Power); // negative damage = heal
                }
                else
                {
                    selected.Cast(player, enemy);
                }
            }
            else
            {
                Console.WriteLine("❌ Invalid choice, turn skipped!");
            }

            if (!enemy.IsAlive) break;

            // Enemy turn (simple attack)
            int enemyAttack = rng.Next(10, 25);
            Console.WriteLine($"\n😈 {enemy.Name} attacks Shivaay for {enemyAttack} damage!");
            player.T
