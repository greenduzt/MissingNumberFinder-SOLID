using MissingNumberFinder_SOLID;
using MissingNumberFinder_SOLID.Services;

/*
 * Main entry point demonstrating the Missing Number Finder application.
 * Showcases SOLID principles through dependency injection and clean architecture.
 */

Console.WriteLine("Searching Missing Numbers - SOLID");
Console.WriteLine("*********************************");
Console.WriteLine();

// Dependency Injection: Creating dependencies, also easily testable and changeable
var findMissingNumber = new FindMissingNumber();
var inputChecker = new InputChecker();
var displayResult = new DisplayResult();
var missingNumberService = new MissingNumberService(findMissingNumber,inputChecker,displayResult);

// Test cases
var testCases = new[]
{
   new int[] { 3, 0, 1 }, // Expected output 2
   new int[] { 9, 6, 4, 2, 3, 5, 7, 0, 1 }, // Expected output 8
   new int[] { 0 }, // Expected output 1
   new int[] { 1, 0 } // Expected output 2

};

// Process each valid test case
foreach (var item in testCases)
{
    missingNumberService.Run(item);
}

Console.WriteLine("=== Error Handling Test Cases ===");

// Test error scenarios to demonstrate input validation
Console.WriteLine("Testing null array:");
missingNumberService.Run(null);

Console.WriteLine("Testing empty array:");
missingNumberService.Run(new int[] { });

Console.WriteLine("Testing array with negative numbers:");
missingNumberService.Run(new int[] { -1, -10 });


Console.WriteLine("Press any key to exit...");
Console.ReadKey();