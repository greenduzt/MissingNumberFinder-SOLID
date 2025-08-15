namespace MissingNumberFinder_SOLID.Interfaces;

// Single Responsibility Principle, responsible for validating the input
public interface IInputChecker
{
    // Performs checks for null values, empty arrays, and invalid data ranges.
    void ValidateInput(int[] numbers);
}
