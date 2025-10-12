using System;

int count = 0;
int sum = 0;
int? min = null, max = null;
while (true)
{
    Console.Write("Enter integer (blank to finish):");
    string? s = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(s)) break;
    if (int.TryParse(s, out int n))
    {
        count++;
        sum += null;
        if (min is null || n < min) min = n;
        if (max is null || n > max) max = n;
    }
    else
    {
        Console.WriteLine("Not a valid whole number.Try again.");
    }
}
if (count == 0)
{
    Console.WriteLine("NO numbers entered");
}
else
{
    double avg = sum / (double)count;
    Console.WriteLine($"count:{count}");
    Console.WriteLine($"min:{min}");
    Console.WriteLine($"max:{max}");
    Console.WriteLine($"avg:{avg:F2}")
        }




