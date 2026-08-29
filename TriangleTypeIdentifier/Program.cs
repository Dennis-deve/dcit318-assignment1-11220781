using System;

class TriangleTypeIdentifier
{
    static void Main()
    {
        Console.WriteLine("=================================");
        Console.WriteLine("      TRIANGLE TYPE IDENTIFIER");
        Console.WriteLine("=================================");

        while (true)
        {
            Console.Write("\nEnter length of side 1: ");
            if (!double.TryParse(Console.ReadLine(), out double side1))
            {
                Console.WriteLine("Invalid input. Please enter a numerical value.");
                continue;
            }

            Console.Write("Enter length of side 2: ");
            if (!double.TryParse(Console.ReadLine(), out double side2))
            {
                Console.WriteLine("Invalid input. Please enter a numerical value.");
                continue;
            }

            Console.Write("Enter length of side 3: ");
            if (!double.TryParse(Console.ReadLine(), out double side3))
            {
                Console.WriteLine("Invalid input. Please enter a numerical value.");
                continue;
            }

            // Check that all sides are positive.
            if (side1 <= 0 || side2 <= 0 || side3 <= 0)
            {
                Console.WriteLine("Invalid triangle. All side lengths must be greater than zero.");
            }
            // Check whether the three sides can form a triangle.
            else if (side1 + side2 <= side3 || side1 + side3 <= side2 || side2 + side3 <= side1)
            {
                Console.WriteLine("Invalid triangle. The given side lengths cannot form a triangle.");
            }
            // Determine the type of triangle.
            else if (side1 == side2 && side2 == side3)
            {
                Console.WriteLine("This is an Equilateral triangle.");
            }
            else if (side1 == side2 || side1 == side3 || side2 == side3)
            {
                Console.WriteLine("This is an Isosceles triangle.");
            }
            else
            {
                Console.WriteLine("This is a Scalene triangle.");
            }

            // Prompt to continue or exit
            Console.Write("\nDo you want to check another triangle? (y/n): ");
            string choice = Console.ReadLine()?.Trim().ToLower();
            
            if (choice != "y")
            {
                break; // Exits the loop and closes the program
            }
        }
    }
}