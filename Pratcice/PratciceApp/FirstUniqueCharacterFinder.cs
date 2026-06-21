using System;
using System.Collections.Generic;
using System.Linq;

namespace PratciceApp;

public static class FirstUniqueCharacterFinder
{
    public static int FindFirstUniqueCharIndex(string s)
    {
        var charCounts = s.GroupBy(c => c).ToDictionary(g => g.Key, g => g.Count());
        return s.Select((c, i) => i).Where(i => charCounts[s[i]] == 1).DefaultIfEmpty(-1).First();
    }

    public static void Run()
    {
        Console.WriteLine("=== First Unique Character Finder ===");
        string input = InputHelper.GetStringInput("Enter a string: ");
        int result = FindFirstUniqueCharIndex(input);
        Console.WriteLine($"Output: {result}");
    }
}
