using System;

class Program
{
    static void Main()
    {
        int? lastChoice = null;

        while (true)
        {
            Console.WriteLine("\n===== UNIT CONVERTER PRO =====");
            Console.WriteLine("1. Kilometers → Miles");
            Console.WriteLine("2. Miles → Kilometers");
            Console.WriteLine("3. Kilograms → Pounds");
            Console.WriteLine("4. Pounds → Kilograms");
            Console.WriteLine("5. Celsius → Fahrenheit");
            Console.WriteLine("6. Fahrenheit → Celsius");
            Console.WriteLine("7. Meters → Feet");
            Console.WriteLine("8. Feet → Meters");
            Console.WriteLine("9. Exit");

            if (lastChoice.HasValue)
                Console.WriteLine($"[Enter] to repeat last choice ({lastChoice})");

            Console.Write("Select option: ");
            string? choiceText = Console.ReadLine()?.Trim();

            int choice;
            if (string.IsNullOrWhiteSpace(choiceText))
            {
                if (lastChoice.HasValue)
                    choice = lastChoice.Value;
                else
                {
                    Console.WriteLine("No previous choice to repeat.");
                    continue;
                }
            }
            else if (!int.TryParse(choiceText, out choice) || choice < 1 || choice > 9)
            {
                Console.WriteLine("Invalid option. Try again.");
                continue;
            }

            if (choice == 9)
            {
                Console.WriteLine("Exiting program. Goodbye!");
                break;
            }

            Console.Write("Enter value to convert: ");
            string? valText = Console.ReadLine()?.Trim();

            if (!double.TryParse(valText, out double value))
            {
                Console.WriteLine("Invalid number. Try again.");
                continue;
            }

            double result = 0;
            string from = "", to = "";

            switch (choice)
            {
                case 1:
                    result = value * 0.621371;
                    from = "km"; to = "mi";
                    break;
                case 2:
                    result = value / 0.621371;
                    from = "mi"; to = "km";
                    break;
                case 3:
                    result = value * 2.20462;
                    from = "kg"; to = "lb";
                    break;
                case 4:
                    result = value / 2.20462;
                    from = "lb"; to = "kg";
                    break;
                case 5:
                    result = (value * 9 / 5) + 32;
                    from = "°C"; to = "°F";
                    break;
                case 6:
                    result = (value - 32) * 5 / 9;
                    from = "°F"; to = "°C";
                    break;
                case 7:
                    result = value * 3.28084;
                    from = "m"; to = "ft";
                    break;
                case 8:
                    result = value / 3.28084;
                    from = "ft"; to = "m";
                    break;
            }

            Console.WriteLine($"{value:F2} {from} = {result:F2} {to}");
            lastChoice = choice;
        }
    }
}