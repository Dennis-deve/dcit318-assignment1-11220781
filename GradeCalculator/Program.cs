using System;

class GradeCalculator
{
    static void Main()
    {
        Console.WriteLine("=================================");
        Console.WriteLine("       GRADE CALCULATOR");
        Console.WriteLine("=================================");

        while (true)
        {
            Console.Write("\nEnter your numerical grade (0-100): ");

            string? input = Console.ReadLine();

            if (int.TryParse(input, out int grade))
            {
                if (grade < 0 || grade > 100)
                {
                    Console.WriteLine("Invalid grade entered. Please enter a value between 0 and 100.");
                }
                else if (grade >= 90)
                {
                    Console.WriteLine("Your letter grade is: A");
                }
                else if (grade >= 80)
                {
                    Console.WriteLine("Your letter grade is: B");
                }
                else if (grade >= 70)
                {
                    Console.WriteLine("Your letter grade is: C");
                }
                else if (grade >= 60)
                {
                    Console.WriteLine("Your letter grade is: D");
                }
                else
                {
                    Console.WriteLine("Your letter grade is: F");
                }
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a numerical value.");
            }

            // Prompt to continue or exit
            Console.Write("\nDo you want to check another grade? (y/n): ");
            string? choice = Console.ReadLine()?.Trim().ToLower();
            
            if (choice != "y")
            {
                break; 
            }
        }
    }
}