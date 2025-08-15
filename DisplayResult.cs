using MissingNumberFinder_SOLID.Interfaces;

namespace MissingNumberFinder_SOLID;

/*
 * Displays missing number detection results.
 * Implements Single Responsibility Principle where responsible for formatting and displaying output.
 */
public class DisplayResult : IDisplayResult
{
    /*
     * Displays the input array and the missing number to the console.
     * Formats output in a readable format.
     */
    public void DisplayOutput(int[] input, int result)
    {
        Console.WriteLine($"Input: [{string.Join(", ", input)}]");
        Console.WriteLine($"Output: {result}");
        Console.WriteLine();
    }

    // Formats the error with a clear details
    public void DisplayErrorMessage(string message)
    {
        Console.WriteLine($"An error has occured : {message}");
    }
}
