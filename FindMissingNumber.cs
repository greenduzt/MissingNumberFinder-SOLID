using MissingNumberFinder_SOLID.Interfaces;

namespace MissingNumberFinder_SOLID;

// Implements missing number detection using mathematical sum formula approach.
public class FindMissingNumber : IMissingNumberFinder
{
    public int SearchMissingNumber(int[] numbers)
    {
        // Calculate expected sum using formula: n*(n+1)/2 where n = array length
        int expectedSum = numbers.Length * (numbers.Length + 1) / 2;

        // Calculate actual sum of all numbers in the array
        int actualSum = numbers.Sum();

        // The missing number is the difference between expected and actual sums
        return expectedSum - actualSum;
    }
}
