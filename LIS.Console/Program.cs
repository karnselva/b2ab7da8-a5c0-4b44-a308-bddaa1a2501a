using LIS.Core;

Console.WriteLine("=== Longest Increasing Subsequence Calculator ===");
Console.WriteLine("Enter a space-separated list of integers (e.g., '6 1 5 9 2'):");

string? input = Console.ReadLine();

try
{
    string result = LongestIncreasingSubsequence.GetLongestIncreasingSubsequence(input);
    
    if (string.IsNullOrEmpty(result))
    {
        Console.WriteLine("Result: (empty)");
    }
    else
    {
        Console.WriteLine($"Longest Increasing Subsequence: {result}");
    }
}
catch (Exception ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"Error: {ex.Message}");
    Console.ResetColor();
}

Console.WriteLine("\nPress any key to exit...");
// Console.ReadKey(); // Commented out for easier testing in non-interactive environments
