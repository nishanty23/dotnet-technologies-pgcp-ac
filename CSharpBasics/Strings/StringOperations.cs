// Practical: Perform common string operations.
// Demonstrates length, case conversion, trimming,
// searching, replacing, and splitting.

namespace StringPracticals;

public static class StringOperations
{
    public static void Run()
    {
        Console.Write("Enter a sentence: ");

        string input = Console.ReadLine() ?? "";

        Console.WriteLine($"Length: {input.Length}");
        Console.WriteLine($"Uppercase: {input.ToUpper()}");
        Console.WriteLine($"Lowercase: {input.ToLower()}");
        Console.WriteLine($"Trimmed: {input.Trim()}");

        Console.Write("Enter a word to search: ");

        string search = Console.ReadLine() ?? "";

        Console.WriteLine(
            $"Contains word: {input.Contains(search)}"
        );

        Console.WriteLine(
            $"After replacement: {input.Replace(search, "CSharp")}"
        );

        string[] words = input.Split(' ');

        Console.WriteLine("Individual words:");

        foreach (string word in words)
        {
            Console.WriteLine(word);
        }
    }
}