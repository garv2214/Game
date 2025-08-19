using System;
using System.Collections.Generic;
using System.Threading;

class Spell
{
    public string Mantra { get; }
    public string Mudra { get; }
    public int MeditationTime { get; } // seconds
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

    public void Cast()
    {
        Console.WriteLine($"\n🕉 Chanting Mantra: {Mantra}");
        Console.WriteLine($"🤲 Performing Mudra: {Mudra}");
        Console.WriteLine($"🧘 Meditation for {MeditationTime} seconds...");

        for (int i = 1; i <= MeditationTime; i++)
        {
            Console.Write(".");
            Thread.Sleep(500); // simulate focus
        }

        Console.WriteLine($"\n✨ Spell Cast! Effect: {Effect}, Power: {Power}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Define some sample spells
        List<Spell> spellBook = new List<Spell>()
        {
            new Spell("Agni-Mantra", "Fire-Mudra", 3, "Unleashes Fireball", 50),
            new Spell("Jal-Mantra", "Water-Mudra", 4, "Summons Healing Rain", 30),
            new Spell("Vayu-Mantra", "Wind-Mudra", 2, "Creates Wind Gust (knockback)", 20),
            new Spell("Vajra-Mantra", "Lightning-Mudra", 5, "Thunder Strike", 70)
        };

        Console.WriteLine("⚡ Welcome to AstraVerse: Spell Casting System ⚡\n");
        Console.WriteLine("Choose a spell to cast:");

        for (int i = 0; i < spellBook.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {spellBook[i].Mantra} + {spellBook[i].Mudra} → {spellBook[i].Effect} (Power {spellBook[i].Power})");
        }

        Console.Write("\nEnter choice: ");
        string input = Console.ReadLine();

        if (int.TryParse(input, out int choice) && choice > 0 && choice <= spellBook.Count)
        {
            Spell selected = spellBook[choice - 1];
            selected.Cast();
        }
        else
        {
            Console.WriteLine("❌ Invalid choice!");
        }
    }
}
