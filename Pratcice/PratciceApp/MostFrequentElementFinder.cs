using System.Linq;

namespace PratciceApp;

internal class MostFrequentElementFinder
{
    public static void Run()
    {
        Console.WriteLine("\n=== Task: Most Frequent Element in Array ===");
        
        while (true)
        {
            int count = InputHelper.GetIntInput("How many numbers in the array? ");
            
            if (count <= 0)
            {
                Console.WriteLine("Please enter a positive number.");
                continue;
            }
            
            int[] arr = InputHelper.GetIntArrayInput(count, $"Enter {count} numbers separated by spaces: ");
            
            if (arr.Length > 0)
            {
                int result = MostFrequentElement(arr);
                Console.WriteLine($"Input: [{string.Join(",", arr)}]");
                Console.WriteLine($"Output: {result}");
                Console.WriteLine();
            }
            
            string continueChoice = InputHelper.GetStringInput("Continue? (yes/no): ");
            if (continueChoice.ToLower() != "yes")
                break;
        }
    }

    public static int MostFrequentElement(int[] nums)
    {
        return nums
            .GroupBy(num => num)
            .OrderByDescending(g => g.Count())
            .First()
            .Key;
    }
}
