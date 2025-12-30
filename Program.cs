using System.Diagnostics.CodeAnalysis;
using System.IO.Pipelines;
using System.Numerics;

decimal num1 = 0;
decimal den1 = 0;
decimal result;


GetUserInput(1); //Get the numerator.
GetUserInput(2); //Get the denominator.


try
{
    result = num1 / den1;
    Console.WriteLine($"Result: {result}");
}
catch (DivideByZeroException)
{
    Console.WriteLine("Error: Cannot divide by zero.");
}
catch (Exception ex)
{
    Console.WriteLine($"An unexpected error has occurred: {ex.Message}");
}
finally
{
    Console.WriteLine("Calculation attempt finished.");
}










void GetUserInput(int numOrDen)
{
    //for numOrDem: 1 = numerator, 2 = denominator

    bool validInput = false;
    string? userInput;
    decimal inputNumber;
    
    

    while(!validInput)
    { 
        if(numOrDen == 1)
        {
            Console.WriteLine("Please enter the Numerator.");
            userInput = Console.ReadLine();
        }
        else if(numOrDen == 2)
        {
            Console.WriteLine("Please enter the Denominator.");
            userInput = Console.ReadLine();
        }
        else
        {
            userInput = "invalid";
        }




        if (decimal.TryParse(userInput, out inputNumber))
        {
            if(numOrDen == 1) num1 = inputNumber;
            else if(numOrDen == 2) den1 = inputNumber;
            Console.WriteLine("Number input recieved.");
            validInput = true;
        }
        else
        {
            Console.WriteLine("Not a valid number. Please try again."); 
        }
    }
    
}