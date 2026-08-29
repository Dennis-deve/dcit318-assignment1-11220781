using System;

class TicketPriceCalculator
{
    static void Main()
    {
        Console.WriteLine("=================================");
        Console.WriteLine("      TICKET PRICE CALCULATOR");
        Console.WriteLine("=================================");

        while (true)
        {
            Console.Write("\nEnter your age: ");

            if (int.TryParse(Console.ReadLine(), out int age))
            {
                if (age < 0)
                {
                    Console.WriteLine("Invalid age entered. Age cannot be negative.");
                }
                else if (age <= 12 || age >= 65)
                {
                    Console.WriteLine("Ticket price: GHC7 (Discounted)");
                }
                else
                {
                    Console.WriteLine("Ticket price: GHC10 (Regular)");
                }
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a numerical value for age.");
            }

            // Prompt to continue or exit
            Console.Write("\nDo you want to check another ticket price? (y/n): ");
            string choice = Console.ReadLine()?.Trim().ToLower();
            
            if (choice != "y")
            {
                break; 
            }
        }
    }
}