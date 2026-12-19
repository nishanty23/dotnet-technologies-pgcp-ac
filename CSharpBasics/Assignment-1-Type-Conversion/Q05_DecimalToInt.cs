// Q5: Convert a decimal value to int and demonstrate
// the loss of the fractional part.

namespace Assignment1;

public static class Q05_DecimalToInt
{
    public static void Run()
    {
        decimal price = 199.99m;

        int result = (int)price;

        Console.WriteLine($"Original decimal: {price}");
        Console.WriteLine($"Converted int: {result}");
    }
}