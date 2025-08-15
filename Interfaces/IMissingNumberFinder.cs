namespace MissingNumberFinder_SOLID.Interfaces;

// Single Responsibility Principle where responsible for searching missing numbers.
public interface IMissingNumberFinder
{
    // The array should contain all numbers from 0 to n except for one missing number.
    int SearchMissingNumber(int[] numbers);
}
