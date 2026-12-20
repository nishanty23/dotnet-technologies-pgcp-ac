// Q7: Convert an int value to char and display
// the corresponding character.

namespace Assignment1;

public static class Q07_IntToChar
{
    public static void Run()
    {
        int number = 66;

        char character = (char)number;

        Console.WriteLine($"Integer: {number}");
        Console.WriteLine($"Character: {character}");
    }
}