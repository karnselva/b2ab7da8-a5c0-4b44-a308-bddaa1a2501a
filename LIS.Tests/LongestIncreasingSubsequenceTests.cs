using LIS.Core;
using Xunit;

namespace LIS.Tests;

public class LongestIncreasingSubsequenceTests
{
    [Fact]
    public void TestCase1_ShouldReturnExpectedSequence()
    {
        var input = "6 1 5 9 2";
        var output = LongestIncreasingSubsequence.GetLongestIncreasingSubsequence(input);

        Assert.Equal("1 5 9", output);
    }

    [Fact]
    public void SingleNumber_ShouldReturnSameNumber()
    {
        var input = "42";
        var output = LongestIncreasingSubsequence.GetLongestIncreasingSubsequence(input);

        Assert.Equal("42", output);
    }

    [Fact]
    public void DecreasingSequence_ShouldReturnFirstElement()
    {
        var input = "9 7 5 3 1";
        var output = LongestIncreasingSubsequence.GetLongestIncreasingSubsequence(input);

        Assert.Equal("9", output);
    }

    [Fact]
    public void EmptyInput_ShouldReturnEmptyString()
    {
        var input = "";
        var output = LongestIncreasingSubsequence.GetLongestIncreasingSubsequence(input);

        Assert.Equal(string.Empty, output);
    }

    [Fact]
    public void InvalidInput_ShouldThrowArgumentException()
    {
        var input = "1 2 a 4";
        Assert.Throws<ArgumentException>(() => LongestIncreasingSubsequence.GetLongestIncreasingSubsequence(input));
    }
}

