// Q2: Convert a double value to int using explicit casting
// and display both original and converted values.

namespace Assignment1;

public static class Q02_ExplicitDoubleToInt
{
    public static void Run()
    {
        double number = 25.89;

        int result = (int)number; // Explicit casting

        Console.WriteLine($"Original double: {number}");
        Console.WriteLine($"Converted int: {result}");
    }
}