// Q6: Convert a char value to int and display
// its numeric Unicode value.

namespace Assignment1;

public static class Q06_CharToInt
{
    public static void Run()
    {
        char letter = 'A';

        int numericValue = letter;

        Console.WriteLine($"Character: {letter}");
        Console.WriteLine($"Numeric value: {numericValue}");
    }
}