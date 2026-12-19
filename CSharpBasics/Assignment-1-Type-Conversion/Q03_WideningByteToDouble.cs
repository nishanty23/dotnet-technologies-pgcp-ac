// Q3: Convert byte -> int -> long -> double
// and display the value at every stage.

namespace Assignment1;

public static class Q03_WideningByteToDouble
{
    public static void Run()
    {
        byte a = 100;

        int b = a;
        long c = b;
        double d = c;

        Console.WriteLine($"Byte: {a}");
        Console.WriteLine($"Int: {b}");
        Console.WriteLine($"Long: {c}");
        Console.WriteLine($"Double: {d}");
    }
}