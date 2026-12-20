// Practical: Accept 5 numbers, display them,
// calculate their sum and average,
// and find the largest and smallest elements.

namespace ArrayPracticals;

public static class ArrayOperations
{
    public static void Run()
    {
        int[] numbers = new int[5];

        for (int i = 0; i < numbers.Length; i++)
        {
            Console.Write($"Enter number {i + 1}: ");
            numbers[i] = int.Parse(Console.ReadLine()!);
        }

        int sum = 0;
        int largest = numbers[0];
        int smallest = numbers[0];

        foreach (int number in numbers)
        {
            sum += number;

            if (number > largest)
                largest = number;

            if (number < smallest)
                smallest = number;
        }

        double average = (double)sum / numbers.Length;

        Console.WriteLine("\nArray: " + string.Join(", ", numbers));
        Console.WriteLine($"Sum: {sum}");
        Console.WriteLine($"Average: {average}");
        Console.WriteLine($"Largest: {largest}");
        Console.WriteLine($"Smallest: {smallest}");
    }
}