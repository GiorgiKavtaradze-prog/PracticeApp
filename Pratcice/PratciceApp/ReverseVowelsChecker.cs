using System.Linq;

namespace PratciceApp;

internal class ReverseVowelsChecker
{
    public static void Run()
    {
        Console.WriteLine("\n=== Task: Reverse Vowels in String ===");
        
        while (true)
        {
            string input = InputHelper.GetStringInput("Enter a string (or 'exit' to quit): ");
            
            if (input.ToLower() == "exit")
                break;
            
            string result = ReverseVowels(input);
            Console.WriteLine($"Input: \"{input}\"");
            Console.WriteLine($"Output: \"{result}\"");
            Console.WriteLine();
        }
    }

    public static string ReverseVowels(string s)
    {
        string vowels = "aeiouAEIOU";
        
        var reversedVowels = s.Where(c => vowels.Contains(c)).Reverse().ToList();
        
        var result = s.Select((c, i) => 
            vowels.Contains(c) ? reversedVowels[reversedVowels.Count - 1 - reversedVowels.Count + s.Take(i + 1).Count(ch => vowels.Contains(ch))] : c
        ).ToList();
    
        var vowelList = new Queue<char>(s.Where(c => vowels.Contains(c)).Reverse());
        return new string(s.Select(c => vowels.Contains(c) ? vowelList.Dequeue() : c).ToArray());
    }
}
