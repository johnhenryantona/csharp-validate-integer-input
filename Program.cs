string? readResult;
bool validEntry = false;
Console.WriteLine("Enter an integer value between 5 and 10: ");
do
{
    readResult = Console.ReadLine();

    int numericValue = 0;
    bool validNumber = false;

    validNumber = int.TryParse(readResult, out numericValue);
    if (validNumber)
    {
        if (numericValue >= 5 && numericValue <= 10)
        {
            validEntry = true;
            Console.WriteLine($"Your input value ({numericValue}) has been accepted.");
        }
        else
        {
            Console.WriteLine($"You entered {numericValue}. Please enter a number between 5 and 10.");
        }
    } else {
        Console.WriteLine("Sorry, you entered an invalid number, please try again");
    }
} while (validEntry == false);