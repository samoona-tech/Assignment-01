using System;

class Program
{
    static void Main()
    {
        Console.Write("Membership (Y/N): ");
        string? member = Console.ReadLine()?.Trim().ToUpper();

        Console.Write("Day type (Weekend/Weekday): ");
        string? day = Console.ReadLine()?.Trim().ToLower();

        double discount;

        if (member == "Y" && day == "weekend")
            discount = 10;
        else if (member == "Y" && day == "weekday")
            discount = 5;
        else if (member == "N" && day == "weekend")
            discount = 3;
        else if (member == "N" && day == "weekday")
            discount = 0;
        else
        {
            Console.WriteLine("Invalid input.");
            return;
        }

        Console.WriteLine($"Discount = {discount}%");
    }
}
using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter marks (0–100): ");
        if (int.TryParse(Console.ReadLine(), out int marks) && marks >= 0 && marks <= 100)
        {
            char grade;

            if (marks >= 85)
                grade = 'A';
            else if (marks >= 70)
                grade = 'B';
            else if (marks >= 55)
                grade = 'C';
            else if (marks >= 40)
                grade = 'D';
            else
                grade = 'F';

            Console.WriteLine($"Grade: {grade}");
        }
        else
        {
            Console.WriteLine("Invalid input — marks must be between 0 and 100.");
        }
    }
}
using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter an integer: ");
        int n = int.Parse(Console.ReadLine()!);

        // Check the sign
        if (n < 0)
            Console.WriteLine("Negative");
        else if (n == 0)
            Console.WriteLine("Zero");
        else
            Console.WriteLine("Positive");

        // Print the word if number is 1, 2, or 3
        switch (n)
        {
            case 1:
                Console.WriteLine("One");
                break;
            case 2:
                Console.WriteLine("Two");
                break;
            case 3:
                Console.WriteLine("Three");
                break;
            default:
                // no action for other numbers
                break;
        }
    }
}
