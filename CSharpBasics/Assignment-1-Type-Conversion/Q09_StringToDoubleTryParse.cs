// Q9: Accept user input and convert it to double
// using double.TryParse(). Display success or failure.

namespace Assignment1;

public static class Q09_StringToDoubleTryParse
{
    public static void Run()
    {
        Console.Write("Enter a decimal number: ");

        string input = Console.ReadLine() ?? "";

        if (double.TryParse(input, out double number))
        {
            Console.WriteLine($"Conversion successful: {number}");
        }
        else
        {
            Console.WriteLine("Invalid input. Conversion failed.");
        }
    }
}