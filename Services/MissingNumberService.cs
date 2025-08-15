namespace MissingNumberFinder_SOLID.Services;

using MissingNumberFinder_SOLID.Interfaces;
using System;

/*
 * This class only orchestrates the workflow. Each dependency has a focused responsibility.
 * Constructor injection through primary constructor. Depends on abstractions (interfaces), not concrete classes
 * 
 * Demonstrates multiple SOLID principles:
 * - Single Responsibility: Only orchestrates workflow, delegates specific tasks to dependencies
 * - Dependency Inversion: Depends on abstractions (interfaces), not concrete implementations
 * - Open/Closed: Can be extended with new implementations without modification
 */

// Primary Constructor 
public class MissingNumberService(IMissingNumberFinder missingNumberFinder, IInputChecker inputChecker, IDisplayResult displayResult)
{
    public void Run(int[] numbers)
    {
        try
        {
            // Validate the input
            inputChecker.ValidateInput(numbers);
            
            // Go through the array to find the missing number
            int result = missingNumberFinder.SearchMissingNumber(numbers);

            // Display the result to the user
            displayResult.DisplayOutput(numbers, result);
        }
        catch (Exception ex)
        {
            // Handle any errors and display error message
            displayResult.DisplayErrorMessage(ex.Message);
        }
    }
}
