// Q4: Convert double -> int -> short using explicit casting
// and display the results.

namespace Assignment1;

public static class Q04_NarrowingDoubleToShort
{
    public static void Run()
    {
        double a = 123.75;

        int b = (int)a;
        short c = (short)b;

        Console.WriteLine($"Double: {a}");
        Console.WriteLine($"Int: {b}");
        Console.WriteLine($"Short: {c}");
    }
}