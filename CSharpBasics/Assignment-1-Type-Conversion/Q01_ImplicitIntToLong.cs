// Q1: Convert an int value to long using implicit conversion
// and display both values.

namespace Assignment1;

public static class Q01_ImplicitIntToLong
{
    public static void Run()
    {
        int number = 1000;

        long result = number; // Implicit conversion

        Console.WriteLine($"Integer value: {number}");
        Console.WriteLine($"Long value: {result}");
    }
}