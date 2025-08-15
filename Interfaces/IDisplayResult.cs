namespace MissingNumberFinder_SOLID.Interfaces;

// Single Reponsibility Principle for displaying results to the console
public interface IDisplayResult
{
    // Displays the input array and the calculated missing number.
    void DisplayOutput(int[] input, int result);

    // Displays an error message when validation or processing fails.
    void DisplayErrorMessage(string message);
}
