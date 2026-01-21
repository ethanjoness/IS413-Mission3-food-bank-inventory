using System;
using System.Collections.Generic;

namespace FoodBankInventory
{
    class Program
    {
        // Inventory list (shared for entire program)
        static List<FoodItem> inventory = new List<FoodItem>();

        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddFoodItem();
                        Pause();
                        break;
                    case "2":
                        DeleteFoodItem();
                        Pause();
                        break;
                    case "3":
                        PrintFoodItems();
                        Pause();
                        break;
                    case "4":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        Pause();
                        break;
                }

            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("\nFood Bank Inventory System");
            Console.WriteLine("1. Add Food Item");
            Console.WriteLine("2. Delete Food Item");
            Console.WriteLine("3. Print Food Items");
            Console.WriteLine("4. Exit");
            Console.Write("Choose an option: ");
        }

        static void AddFoodItem()
        {
            Console.Write("Enter food name: ");
            string name = Console.ReadLine();

            Console.Write("Enter category: ");
            string category = Console.ReadLine();

            int quantity;
            while (true)
            {
                Console.Write("Enter quantity: ");
                if (int.TryParse(Console.ReadLine(), out quantity) && quantity > 0)
                    break;

                Console.WriteLine("Quantity must be a positive number.");
            }

            DateTime expirationDate;
            while (true)
            {
                Console.Write("Enter expiration date (MM/DD/YYYY): ");
                if (DateTime.TryParse(Console.ReadLine(), out expirationDate))
                    break;

                Console.WriteLine("Invalid date format.");
            }

            FoodItem item = new FoodItem(name, category, quantity, expirationDate);
            inventory.Add(item);

            Console.WriteLine("Food item added successfully.");
        }

        static void DeleteFoodItem()
        {
            if (inventory.Count == 0)
            {
                Console.WriteLine("No food items to delete.");
                return;
            }

            // Show the list first
            PrintFoodItems();

            int choice;
            while (true)
            {
                Console.Write("\nEnter the number of the item to delete: ");
                if (int.TryParse(Console.ReadLine(), out choice) &&
                    choice >= 1 &&
                    choice <= inventory.Count)
                {
                    break;
                }

                Console.WriteLine("Invalid selection. Try again.");
            }

            FoodItem removed = inventory[choice - 1];
            inventory.RemoveAt(choice - 1);

            Console.WriteLine($"Deleted: {removed.Name}");
        }


        static void PrintFoodItems()
        {
            if (inventory.Count == 0)
            {
                Console.WriteLine("No food items in inventory.");
                return;
            }

            Console.WriteLine("\nCurrent Food Items:");
            for (int i = 0; i < inventory.Count; i++)
            {
                FoodItem item = inventory[i];
                string expired = item.ExpirationDate < DateTime.Today ? " (EXPIRED)" : "";

                Console.WriteLine(
                    $"{i + 1}. {item.Name} | {item.Category} | Qty: {item.Quantity} | Expires: {item.ExpirationDate.ToShortDateString()}{expired}"
                );
            }
        }
        static void Pause()
        {
            Console.WriteLine("\nPress Enter to continue...");
            Console.ReadLine();
        }

    }
}