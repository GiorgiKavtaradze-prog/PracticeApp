using System;
using System.Linq;

namespace PratciceApp;

public static class SentencePartCounter
{
    public static int CountParts(string input)
    {
        return input.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
    }

    public static void Run()
    {
        Console.WriteLine("=== Sentence Part Counter ===");
        string input = InputHelper.GetStringInput("Enter a sentence: ");
        int result = CountParts(input);
        Console.WriteLine($"Output: {result}");
    }
}
