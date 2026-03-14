using System;
using System.Collections.Generic;
using System.Linq;

namespace ExpenseTracker
{
    // 1. Define the structure of an Expense
    public class Expense
    {
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public string Category { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // 2. Create a List to store the data while the app is running
            List<Expense> expenses = new List<Expense>();
            bool running = true;

            Console.WriteLine("--- Welcome to your C# Expense Tracker ---");

            while (running)
            {
                Console.WriteLine("\nChoose an option: [1] Add Expense [2] View All [3] Total Spending [4] Exit");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        // 3. Logic to Add an Expense
                        Console.Write("Enter description: ");
                        string desc = Console.ReadLine();
                        
                        Console.Write("Enter amount: ");
                        // Using decimal.TryParse is a "Pro" move from the exam!
                        if (decimal.TryParse(Console.ReadLine(), out decimal amt))
                        {
                            expenses.Add(new Expense { Description = desc, Amount = amt });
                            Console.WriteLine("Saved!");
                        }
                        else 
                        { 
                            Console.WriteLine("Invalid amount. Try again."); 
                        }
                        break;

                    case "2":
                        // 4. Logic to View Expenses
                        Console.WriteLine("\n--- Your Expenses ---");
                        foreach (var e in expenses)
                        {
                            Console.WriteLine($"- {e.Description}: ${e.Amount}");
                        }
                        break;

                    case "3":
                        // 5. Use LINQ to sum the total (very common in interviews)
                        decimal total = expenses.Sum(e => e.Amount);
                        Console.WriteLine($"\nTotal Spent so far: ${total}");
                        break;

                    case "4":
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }
    }
}