using System;
using System.Collections.Generic;

class Clan
{
    public string Name { get; }
    public string Element { get; }
    public string SpecialAbility { get; }
    public int PowerBoost { get; }

    public Clan(string name, string element, string specialAbility, int powerBoost)
    {
        Name = name;
        Element = element;
        SpecialAbility = specialAbility;
        PowerBoost = powerBoost;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"\n🏹 Clan: {Name}");
        Console.WriteLine($"🌌 Element: {Element}");
        Console.WriteLine($"✨ Ability: {SpecialAbility}");
        Console.WriteLine($"⚡ Power Boost: +{PowerBoost}\n");
    }
}

class Player
{
    public string Name { get; }
    public Clan PlayerClan { get; }
    public int BasePower { get; private set; }

    public Player(string name, Clan clan)
    {
        Name = name;
        PlayerClan = clan;
        BasePower = 50; // base starting power
    }

    public void ShowStats()
    {
        Console.WriteLine($"\n🧝 Player: {Name}");
        Console.WriteLine($"Belongs to {PlayerClan.Name} Clan");
        Console.WriteLine($"🔥 Total Power: {BasePower + PlayerClan.PowerBoost}\n");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Define some clans
        Clan agniClan = new Clan("AgniRakshak", "Fire", "Flames deal +10 extra damage", 10);
        Clan jalClan = new Clan("JalRakshak", "Water", "Healing restores +15 extra HP", 15);
        Clan vayuClan = new Clan("VayuRakshak", "Air", "Speed grants extra turn chance", 12);
        Clan vajraClan = new Clan("VajraRakshak", "Lightning", "Critical hit chance increased", 20);

        List<Clan> clans = new List<Clan>() { agniClan, jalClan, vayuClan, vajraClan };

        Console.WriteLine("⚔️ Welcome to AstraVerse: Choose Your Clan ⚔️\n");

        for (int i = 0; i < clans.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {clans[i].Name} ({clans[i].Element}) → {clans[i].SpecialAbility}");
        }

        Console.Write("\nEnter your choice: ");
        int choice = Convert.ToInt32(Console.ReadLine());

        if (choice < 1 || choice > clans.Count)
        {
            Console.WriteLine("❌ Invalid choice! Defaulting to Fire Clan.");
            choice = 1;
        }

        Clan selectedClan = clans[choice - 1];

        Console.Write("\nEnter your player name: ");
        string playerName = Console.ReadLine();

        Player hero = new Player(playerName, selectedClan);

        Console.WriteLine("\n🌟 Your Clan and Stats:");
        selectedClan.ShowInfo();
        hero.ShowStats();
    }
}
