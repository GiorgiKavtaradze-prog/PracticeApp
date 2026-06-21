using System;
using System.Linq;

namespace PratciceApp;

public static class AnagramChecker
{
    public static bool AreAnagrams(string s1, string s2)
    {
        if (s1.Length != s2.Length) return false;
        return s1.OrderBy(c => c).SequenceEqual(s2.OrderBy(c => c));
    }

    public static void Run()
    {
        Console.WriteLine("=== Anagram Checker ===");
        string s1 = InputHelper.GetStringInput("Enter first string: ");
        string s2 = InputHelper.GetStringInput("Enter second string: ");
        bool result = AreAnagrams(s1, s2);
        Console.WriteLine($"Output: {result}");
    }
}
