using System;

bool TryReadInt(string prompt, int attempts,out int value)
{
    value = 0;
    for (int i = 1; i <= attempts; i++)
    {
        Console.Write(prompt);
        string? s = Console.ReadLine();
        if (int.TryParse(s, out value))
        {
            return true;
        }
        Console.WriteLine($"invalid integer(attempt{i}/{attempts}).");
    }
    return false;
}
if (TryReadInt("enter your age:", 3, out int age))
{
    Console.WriteLine($"thanks. age recorded: {age}");
}
else
{
    Console.WriteLine("too many invalid attempts. exiting");
}

