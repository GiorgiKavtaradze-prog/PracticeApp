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
            if (input.Equals("exit", StringComparison.OrdinalIgnoreCase))
                break;
            var words = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            Console.WriteLine($"Input: \"{input}\"");
            Console.WriteLine($"Word lengths: {string.Join(",", words.Select(w => w.Length))}");
            Console.WriteLine($"Output: {AverageWordLength(input)}");
            Console.WriteLine();
        }
    }

    public static int AverageWordLength(string sentence) =>
        sentence.Split(' ', StringSplitOptions.RemoveEmptyEntries) is { Length: > 0 } words
            ? (int)Math.Round(words.Average(w => w.Length))
            : 0;
}
