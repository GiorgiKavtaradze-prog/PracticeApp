using System;
using System.Linq;

namespace PratciceApp;

public static class RepeatedSubstringChecker
{
    public static bool IsRepeatedSubstring(string s)
    {
        int n = s.Length;
        return Enumerable.Range(1, n / 2)
            .Where(d => n % d == 0)
            .Any(d => string.Concat(Enumerable.Repeat(s.Substring(0, d), n / d)) == s);
    }

    public static void Run()
    {
        Console.WriteLine("=== Repeated Substring Checker ===");
        string input = InputHelper.GetStringInput("Enter a string: ");
        bool result = IsRepeatedSubstring(input);
        Console.WriteLine($"Output: {result}");
    }
}
