using MissingNumberFinder_SOLID.Interfaces;

namespace MissingNumberFinder_SOLID;

/*
 * Validates input arrays for missing number detection.
 * Implements Single Responsibility Principle - handles only input validation logic.
*/
public class InputChecker : IInputChecker
{
    public void ValidateInput(int[] numbers)
    {
        // Checking if the array is null, if so throws null value exception
        if(numbers ==  null)
            throw new ArgumentNullException("Array cannot be null", nameof(numbers));
    
        // Checking if the length is zero, if so throws an argument exception
        if(numbers.Length == 0)
            throw new ArgumentException("Array cannot be empty", nameof(numbers));

        // Array contains only non-negative numbers (0 to n range requirement)
        if (numbers.Any(x => x < 0))
            throw new ArgumentException("Array must contains positive numbers only", nameof(numbers));

    }
}
