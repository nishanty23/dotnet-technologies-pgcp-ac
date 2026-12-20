// Q8: Accept a numeric string and convert it to int
// using int.Parse().

namespace Assignment1;

public static class Q08_StringToIntParse
{
    public static void Run()
    {
        Console.Write("Enter a number: ");

        string input = Console.ReadLine() ?? "";

        int number = int.Parse(input);

        Console.WriteLine($"Converted integer: {number}");
    }
}