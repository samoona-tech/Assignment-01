using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter number of temperature readings (N): ");
        string? nText = Console.ReadLine()?.Trim();

        if (!int.TryParse(nText, out int N) || N <= 0)
        {
            Console.WriteLine("❌ Invalid input: N must be a positive number.");
            return;
        }

        int[] temps = new int[N];

        for (int i = 0; i < N; i++)
        {
            while (true)
            {
                Console.Write($"Enter temperature #{i + 1}: ");
                string? tText = Console.ReadLine()?.Trim();

                if (int.TryParse(tText, out int temp))
                {
                    temps[i] = temp;
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter an integer temperature.");
                }
            }
        }

        int min = temps[0];
        int max = temps[0];
        long sum = 0;

        for (int i = 0; i < N; i++)
        {
            int t = temps[i];
            if (t < min) min = t;
            if (t > max) max = t;
            sum += t;
        }

        double avg = sum / (double)N;

        Console.WriteLine();
        Console.WriteLine("===== TEMPERATURE STATS =====");
        Console.WriteLine($"Minimum: {min}°C");
        Console.WriteLine($"Maximum: {max}°C");
        Console.WriteLine($"Average: {avg:F2}°C");

        Console.WriteLine();
        Console.WriteLine("===== HISTOGRAM =====");

        for (int i = 0; i < N; i++)
        {
            Console.Write($"{temps[i],5}°C | ");
            for (int j = 0; j < Math.Abs(temps[i]); j++)
                Console.Write("*");
            Console.WriteLine();
        }
    }
}