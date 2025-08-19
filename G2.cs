using System;

class Program
{
    static void Main(string[] args)
    {
        string[] inventory = new string[5]; // Max 5 items
        int itemCount = 0;

        Console.WriteLine("=== Inventory System ===");

        while (true)
        {
            Console.WriteLine("\nChoose an option:");
            Console.WriteLine("1. Add Item");
            Console.WriteLine("2. View Inventory");
            Console.WriteLine("3. Exit");

            Console.Write("Enter choice: ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                if (itemCount < inventory.Length)
                {
                    Console.Write("Enter item name: ");
                    string item = Console.ReadLine();
                    inventory[itemCount] = item;
                    itemCount++;
                    Console.WriteLine($"{item} added to inventory!");
                }
                else
                {
                    Console.WriteLine("Inventory full! Cannot add more items.");
                }
            }
            else if (choice == "2")
            {
                Console.WriteLine("\nYour Inventory:");
                for (int i = 0; i < itemCount; i++)
                {
                    Console.WriteLine($"- {inventory[i]}");
                }

                if (itemCount == 0)
                {
                    Console.WriteLine("(empty)");
                }
            }
            else if (choice == "3")
            {
                Console.WriteLine("Exiting Inventory System. Goodbye!");
                break;
            }
            else
            {
                Console.WriteLine("Invalid choice. Please try again.");
            }
        }
    }
}
