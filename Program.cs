/*
Integer Input Validation Program
Demonstrates safe input validation using TryParse, range checking, and do-while loops.
Prompts the user to enter an integer between 5 and 10, validating both type and range,
and continues prompting until valid input is received.
*/

// Variable to store user input from console
// Nullable (?) to handle potential null return from ReadLine()
string? readResult;

// Flag to control the validation loop
// Remains false until valid input within range is received
bool validEntry = false;

// Display initial prompt to user
Console.WriteLine("Enter an integer value between 5 and 10: ");

// Do-while loop ensures prompt executes at least once
// Continues looping until validEntry becomes true
do
{
    // Read user input from console
    readResult = Console.ReadLine();

    // Variable to store the parsed integer value
    // Initialized to 0 as a safe default
    int numericValue = 0;
    
    // Flag to track whether the parsing was successful
    bool validNumber = false;

    // Attempt to parse the input string to an integer
    // TryParse returns true if successful and outputs the value to numericValue
    // Returns false if input cannot be converted (e.g., "abc", "12.5", empty string)
    validNumber = int.TryParse(readResult, out numericValue);
    
    // Check if parsing was successful (input is a valid integer)
    if (validNumber)
    {
        // Second layer of validation: check if value is within acceptable range
        // Uses >= and <= for inclusive range (5, 6, 7, 8, 9, 10 are all valid)
        if (numericValue >= 5 && numericValue <= 10)
        {
            // Input passes both type and range validation
            validEntry = true; // Set flag to exit loop
            Console.WriteLine($"Your input value ({numericValue}) has been accepted.");
        }
        else
        {
            // Input is a valid integer but outside the acceptable range
            Console.WriteLine($"You entered {numericValue}. Please enter a number between 5 and 10.");
        }
    } 
    else 
    {
        // Parsing failed - input is not a valid integer (e.g., letters, symbols, empty)
        Console.WriteLine("Sorry, you entered an invalid number, please try again");
    }
} while (validEntry == false); // Continue looping until valid input is received