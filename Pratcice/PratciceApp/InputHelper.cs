using System;
using System.Linq;

namespace PratciceApp;

public static class InputHelper
{
    public static int GetIntInput(string message)
    {
        foreach (var _ in Enumerable.Range(0, int.MaxValue))
        {
            Console.Write(message);
            if (int.TryParse(Console.ReadLine(), out var result))
            {
                return result;
            }
            Console.WriteLine("Invalid format. Please enter an integer.");
        }
        return default;
    }

    public static int[] GetIntArrayInput(int count, string message)
    {
        foreach (var _ in Enumerable.Range(0, int.MaxValue))
        {
            Console.Write(message);
            string? input = Console.ReadLine();
            if (input != null)
            {
                string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == count)
                {
                    int?[] parsed = parts
                        .Select(part => int.TryParse(part, out var num) ? num : (int?)null)
                        .ToArray();

                    if (parsed.All(x => x.HasValue))
                    {
                        return parsed.Cast<int>().ToArray();
                    }

                    Console.WriteLine("Invalid input. Please enter valid integers.");
                }
                else
                {
                    Console.WriteLine($"Please enter exactly {count} numbers.");
                }
            }
        }
        return Array.Empty<int>();
    }

    public static string GetStringInput(string message)
    {
        while (true)
        {
            Console.Write(message);
            string? input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
            {
                return input;
            }
            Console.WriteLine("Invalid input. Please enter a non-empty string.");
        }
    }
}
