# csharp-validate-integer-input

A C# console application demonstrating input validation with range checking and error handling.

## Description

This program prompts the user to enter an integer between 5 and 10, validating both that the input is a valid integer and that it falls within the specified range. The application continues prompting until valid input is received, demonstrating proper input validation techniques and user feedback.

This project showcases essential programming concepts including input validation, type conversion, do-while loops, and defensive programming practices.

## How to Run

```bash
dotnet run
```

## Example Output

### Successful Input
```
Enter an integer value between 5 and 10: 
7
Your input value (7) has been accepted.
```

### Invalid Range
```
Enter an integer value between 5 and 10: 
15
You entered 15. Please enter a number between 5 and 10.
3
You entered 3. Please enter a number between 5 and 10.
8
Your input value (8) has been accepted.
```

### Invalid Input (Non-Numeric)
```
Enter an integer value between 5 and 10: 
abc
Sorry, you entered an invalid number, please try again
hello
Sorry, you entered an invalid number, please try again
7
Your input value (7) has been accepted.
```

## Validation Flow

```
User Input → Parse Check → Range Check → Accept/Reject
     ↓            ↓             ↓             ↓
  "abc"      ❌ Invalid   N/A          Retry
  "15"       ✅ Valid    ❌ Out        Retry
  "7"        ✅ Valid    ✅ In         Accept
```

## Concepts Demonstrated

### 1. Do-While Loop
Ensures the prompt executes at least once and continues until valid input is received:
```csharp
do {
    // Validation logic
} while (validEntry == false);
```

**Key characteristics:**
- Executes code block before checking condition
- Guarantees at least one iteration
- Perfect for input validation scenarios

### 2. int.TryParse() Method
Safely converts string input to integer without throwing exceptions:
```csharp
bool validNumber = int.TryParse(readResult, out numericValue);
```

**How it works:**
- Returns `true` if conversion succeeds, `false` otherwise
- Uses `out` parameter to return the converted value
- Prevents crashes from invalid input (unlike `int.Parse()`)

### 3. Range Validation
Checks if the value falls within acceptable bounds:
```csharp
if (numericValue >= 5 && numericValue <= 10)
```

**Validation types:**
- **Type validation**: Is it an integer?
- **Range validation**: Is it between 5 and 10?
- Both must pass for input acceptance

### 4. Boolean Flags
Uses boolean variables to control program flow:
- `validEntry`: Tracks whether acceptable input has been received
- `validNumber`: Indicates if parsing was successful

### 5. Nullable Reference Types
```csharp
string? readResult;
```
The `?` indicates the variable can be null, following modern C# best practices.

## Input Validation Best Practices

### 1. Two-Layer Validation
✅ **This program uses:**
```csharp
// Layer 1: Type validation
if (int.TryParse(readResult, out numericValue))
{
    // Layer 2: Range validation
    if (numericValue >= 5 && numericValue <= 10)
    {
        // Accept input
    }
}
```

❌ **What to avoid:**
```csharp
// No type validation - crashes on invalid input!
int value = int.Parse(readResult);
```

### 2. Clear Error Messages
- **Type error**: "Sorry, you entered an invalid number"
- **Range error**: "You entered 15. Please enter a number between 5 and 10"
- **Success**: "Your input value (7) has been accepted"

### 3. User-Friendly Loop
- Initial prompt before loop starts
- Reprompts automatically on invalid input
- No need to re-display instructions each time

## Why Use TryParse Instead of Parse?

### int.Parse() - Can Crash
```csharp
int value = int.Parse("abc"); // ❌ Throws FormatException - crashes program!
```

### int.TryParse() - Safe
```csharp
if (int.TryParse("abc", out int value)) {
    // This block won't execute
} else {
    // Handle invalid input gracefully ✅
}
```

**Key differences:**
| Method | Invalid Input | Performance | Use Case |
|--------|---------------|-------------|----------|
| `Parse()` | Throws exception | Slower (when fails) | Known valid input |
| `TryParse()` | Returns false | Faster | User input validation |

## Real-World Applications

This validation pattern is essential in:

- **Age Verification**: Ensure user is within valid age range (18-120)
- **Quantity Selection**: Validate order quantities (1-99)
- **PIN Entry**: Validate 4-6 digit PINs
- **Rating Systems**: Accept ratings 1-5 or 1-10
- **Port Numbers**: Validate network ports (1-65535)
- **Menu Selection**: Accept valid menu options (1-5)
- **Temperature Input**: Ensure reasonable temperature ranges
- **Score Entry**: Validate test scores (0-100)

## Enhanced Validation Examples

### Email Validation
```csharp
bool validEmail = false;
do {
    string email = Console.ReadLine();
    validEmail = email.Contains("@") && email.Contains(".");
    if (!validEmail)
        Console.WriteLine("Invalid email format");
} while (!validEmail);
```

### Multiple Range Validation
```csharp
// Accept 1-10 OR 20-30
if ((value >= 1 && value <= 10) || (value >= 20 && value <= 30))
{
    validEntry = true;
}
```

### Password Strength
```csharp
bool strongPassword = password.Length >= 8 && 
                      password.Any(char.IsDigit) &&
                      password.Any(char.IsUpper);
```

## Possible Enhancements

### 1. Input Limit
```csharp
int attempts = 0;
const int maxAttempts = 3;

do {
    // Validation logic
    attempts++;
    if (attempts >= maxAttempts) {
        Console.WriteLine("Too many invalid attempts. Exiting.");
        return;
    }
} while (!validEntry);
```

### 2. Custom Range Parameters
```csharp
Console.Write("Enter minimum value: ");
int min = int.Parse(Console.ReadLine());
Console.Write("Enter maximum value: ");
int max = int.Parse(Console.ReadLine());

// Then validate against custom range
if (numericValue >= min && numericValue <= max)
```

### 3. Multiple Value Input
```csharp
List<int> values = new List<int>();
for (int i = 0; i < 3; i++) {
    // Validate and collect 3 values
}
```

### 4. Exception Logging
```csharp
if (!validNumber) {
    Console.WriteLine($"Invalid input: '{readResult}' at {DateTime.Now}");
    // Log to file for debugging
}
```

## Code Structure

```
Program.cs
├── Variable Initialization
│   ├── readResult (stores user input)
│   └── validEntry (loop control flag)
├── Initial Prompt
└── Validation Loop (do-while)
    ├── Read Input
    ├── Type Validation (TryParse)
    │   ├── Success Branch
    │   │   ├── Range Validation
    │   │   │   ├── Accept (5-10)
    │   │   │   └── Reject (out of range)
    │   └── Failure Branch (invalid number)
    └── Loop Condition Check
```

## Common Pitfalls to Avoid

### ❌ Using Parse Instead of TryParse
```csharp
int value = int.Parse(Console.ReadLine()); // Crashes on "abc"
```

### ❌ Not Initializing Variables
```csharp
int numericValue; // Error: use of unassigned local variable
```

### ❌ Infinite Loop without Exit Condition
```csharp
while (true) {
    // No way to break out!
}
```

### ❌ Inclusive vs Exclusive Ranges
```csharp
if (value > 5 && value < 10)  // ❌ Excludes 5 and 10
if (value >= 5 && value <= 10) // ✅ Includes 5 and 10
```

## Learning Outcomes

After completing this project, you should understand:
- ✅ How to validate user input safely with `TryParse()`
- ✅ How to use do-while loops for guaranteed execution
- ✅ How to implement range checking with logical operators
- ✅ How to use boolean flags for flow control
- ✅ How to provide clear user feedback for validation errors
- ✅ The difference between `Parse()` and `TryParse()`
- ✅ How to handle nullable reference types in modern C#

## Challenge Yourself

Try implementing these variations:
1. Accept decimal numbers (use `double.TryParse()`)
2. Validate multiple inputs and calculate their average
3. Add a "quit" option to exit before entering valid input
4. Implement a countdown showing remaining attempts
5. Create a method that accepts min/max as parameters
6. Add support for comma-separated input (e.g., "5,7,9")
7. Validate that input is an even or odd number within range
