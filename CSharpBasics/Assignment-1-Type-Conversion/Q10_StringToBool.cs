// Q10: Convert a string containing "true" or "false"
// into a bool value.

namespace Assignment1;

public static class Q10_StringToBool
{
    public static void Run()
    {
        string input = "true";

        bool result = bool.Parse(input);

        Console.WriteLine($"Original string: {input}");
        Console.WriteLine($"Converted bool: {result}");
    }
}