using System;

class Calculator
{
    // Method overloading
    public static int Add(int a, int b)
    {
        return a + b;
    }

    public static double Add(double a, double b)
    {
        return a + b;
    }

    // Optional parameter
    public static void Greet(string name = "Guest")
    {
        Console.WriteLine("Hello " + name);
    }

    // Params
    public static int Sum(params int[] numbers)
    {
        int total = 0;

        foreach (int n in numbers)
            total += n;

        return total;
    }

    static void Main()
    {
        Console.WriteLine(Add(10, 20));
        Console.WriteLine(Add(10.5, 20.5));

        Greet();
        Greet(name: "Nishant");

        Console.WriteLine(Sum(1, 2, 3, 4, 5));
    }
}