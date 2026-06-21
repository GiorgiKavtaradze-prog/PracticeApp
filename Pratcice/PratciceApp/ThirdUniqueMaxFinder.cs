using System;
using System.Linq;

namespace PratciceApp;

public static class ThirdUniqueMaxFinder
{
    public static int FindThirdUniqueMax(int[] nums)
    {
        var distinctSorted = nums.Distinct().OrderByDescending(x => x).ToArray();
        return distinctSorted.Length >= 3 ? distinctSorted[2] : distinctSorted[0];
    }

    public static void Run()
    {
        Console.WriteLine("=== Third Unique Maximum Finder ===");
        int count = InputHelper.GetIntInput("Enter the number of elements: ");
        int[] nums = InputHelper.GetIntArrayInput(count, $"Enter {count} integers separated by space: ");
        int result = FindThirdUniqueMax(nums);
        Console.WriteLine($"Output: {result}");
    }
}
