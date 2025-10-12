using System;

string first = "";
sring last = "";
while (true)
{
    Console.Write("first name:");
    var s = Console.readline();
    if (!string.IsNullOrWhiteSpace(s))
    {
        first = s.Trim();
        break;
    }
    Console.WriteLine("please enter a non-empty first name");
}
while (true)
{
    Console.Write("last name:");
    var s = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(s))
    {
        last = s.Trim();
        break;
    }
    Console.WriteLine("please enter a non-empty last name");
}
string initials =
    $"{char.ToUpperInvariant(first[0])}.{char.ToUpperInvariant(last[0])}";
Console.WriteLine("Hello,{first}{last}({initials})");



