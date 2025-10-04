using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter your name: ");
        string? name = Console.ReadLine()?.Trim();

        Console.Write("Enter your city: ");
        string? city = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(city))
        {
            Console.WriteLine("❌ Invalid input: Name or city cannot be empty.");
            return;
        }

        Console.Write("Enter your age: ");
        string? ageText = Console.ReadLine()?.Trim();

        if (!int.TryParse(ageText, out int age))
        {
            Console.WriteLine("❌ Invalid input: Age must be a number.");
            return;
        }

        if (age <= 0 || age > 120)
        {
            Console.WriteLine("❌ Invalid input: Age should be between 1 and 120.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine("===== PROFILE SUMMARY =====");
        Console.WriteLine($"Name: {name}");
        Console.WriteLine($"Age: {age}");
        Console.WriteLine($"City: {city}");

        char initial = char.ToUpper(name[0]);
        Console.WriteLine($"Initial: {initial}.");

        Console.WriteLine($"Hello {name}! Nice to meet someone from {city}. 😊");
    }
}