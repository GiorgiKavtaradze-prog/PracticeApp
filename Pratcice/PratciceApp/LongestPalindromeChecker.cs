using System.Linq;

namespace PratciceApp;

internal class LongestPalindromeChecker
{
    public static void Run()
    {
        Console.WriteLine("\n=== Task: Longest Palindromic Substring ===");
        
        while (true)
        {
            string input = InputHelper.GetStringInput("Enter a string (or 'exit' to quit): ");
            
            if (input.ToLower() == "exit")
                break;
            
            string result = LongestPalindrome(input);
            Console.WriteLine($"Input: \"{input}\"");
            Console.WriteLine($"Output: \"{result}\"");
            Console.WriteLine();
        }
    }

    public static string LongestPalindrome(string s)
    {
        if (s == null || s.Length < 1)
            return "";
    
        var palindromes = Enumerable.Range(0, s.Length)
            .SelectMany(i => new[] 
            { 
                ExpandAroundCenter(s, i, i),
                ExpandAroundCenter(s, i, i + 1) 
            })
            .ToList();
        
        return palindromes.OrderByDescending(p => p.Length).First();
    }

    private static string ExpandAroundCenter(string s, int left, int right)
    {
        while (left >= 0 && right < s.Length && s[left] == s[right])
        {
            left--;
            right++;
        }
        
        return s.Substring(left + 1, right - left - 1);
    }
}
