namespace LIS.Core;

/// <summary>
/// Provides methods for calculating the Longest Increasing Subsequence (LIS).
/// </summary>
public static class LongestIncreasingSubsequence
{
    /// <summary>
    /// Computes the longest increasing subsequence of a space-separated string of integers.
    /// </summary>
    /// <param name="input">A string containing integers separated by spaces.</param>
    /// <returns>A space-separated string representing the longest increasing subsequence.</returns>
    /// <exception cref="ArgumentException">Thrown when the input contains non-integer values.</exception>
    public static string GetLongestIncreasingSubsequence(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return string.Empty;
        }

        int[] numbers;
        try
        {
            numbers = input
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToArray();
        }
        catch (FormatException ex)
        {
            throw new ArgumentException("Input string contains invalid characters. Only space-separated integers are allowed.", nameof(input), ex);
        }

        if (numbers.Length == 0)
        {
            return string.Empty;
        }

        int length = numbers.Length;
        int[] dp = new int[length];
        int[] prev = new int[length];

        // Initialize LIS values for all indexes
        for (int i = 0; i < length; i++)
        {
            dp[i] = 1;
            prev[i] = -1;
        }

        int maxLen = 1;
        int endIndex = 0;

        // Compute LIS values in bottom-up manner
        for (int i = 1; i < length; i++)
        {
            for (int j = 0; j < i; j++)
            {
                if (numbers[j] < numbers[i] && dp[j] + 1 > dp[i])
                {
                    dp[i] = dp[j] + 1;
                    prev[i] = j;
                }
            }

            if (dp[i] > maxLen)
            {
                maxLen = dp[i];
                endIndex = i;
            }
        }

        // Reconstruct the sequence
        var result = new List<int>();
        int current = endIndex;
        while (current != -1)
        {
            result.Add(numbers[current]);
            current = prev[current];
        }

        result.Reverse();

        return string.Join(" ", result);
    }
}
