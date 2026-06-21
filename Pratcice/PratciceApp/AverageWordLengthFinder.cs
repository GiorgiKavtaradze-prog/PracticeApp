using System.Linq;

namespace PratciceApp;

internal class AverageWordLengthFinder
{
    public static void Run()
    {
        Console.WriteLine("\n=== Task: Average Word Length in Sentence ===");
        
        while (true)
        {
            string input = InputHelper.GetStringInput("Enter a sentence (or 'exit' to quit): ");
            
            if (input.ToLower() == "exit")
                break;
            
            int result = AverageWordLength(input);
            var words = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            var lengths = string.Join(",", words.Select(w => w.Length));
            
            Console.WriteLine($"Input: \"{input}\"");
            Console.WriteLine($"Word lengths: {lengths}");
            Console.WriteLine($"Output: {result}");
            Console.WriteLine();
        }
    }

    public static int AverageWordLength(string sentence)
    {
        var words = sentence
            .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
            .ToList();
        
        if (words.Count == 0)
            return 0;
        
        int totalLength = words.Sum(word => word.Length);
        int average = (int)Math.Round((double)totalLength / words.Count);
        
        return average;
    }
}
