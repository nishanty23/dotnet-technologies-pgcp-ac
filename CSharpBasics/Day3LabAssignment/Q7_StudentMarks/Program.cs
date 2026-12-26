
using System;

class ScoreBoard
{
    // Internal array storing six scores.
    private int[] scores = new int[6];

    // Custom indexer.
    public int this[int index]
    {
        get
        {
            if (index < 0 || index >= scores.Length)
            {
                throw new IndexOutOfRangeException("Invalid score index.");
            }

            return scores[index];
        }

        set
        {
            if (index < 0 || index >= scores.Length)
            {
                throw new IndexOutOfRangeException("Invalid score index.");
            }

            scores[index] = value;
        }
    }
}

class Program
{
    static void Main()
    {
        // Jagged array: Three students with different subjects.
        int[][] studentMarks =
        {
            new int[] { 85, 90, 78 },
            new int[] { 70, 88 },
            new int[] { 95, 92, 89, 80 }
        };

        Console.WriteLine("STUDENT MARKS:");

        for (int i = 0; i < studentMarks.Length; i++)
        {
            Console.Write($"Student {i + 1}: ");

            for (int j = 0; j < studentMarks[i].Length; j++)
            {
                Console.Write(studentMarks[i][j] + " ");
            }

            Console.WriteLine();
        }

        // Normal array for System.Array demonstrations.
        int[] scores = { 45, 90, 65, 80, 35, 75 };

        Console.WriteLine("\nOriginal Scores:");

        foreach (int score in scores)
        {
            Console.Write(score + " ");
        }

        // Sorting the array.
        Array.Sort(scores);

        Console.WriteLine("\n\nSorted Scores:");

        foreach (int score in scores)
        {
            Console.Write(score + " ");
        }

        // Finding the first score greater than 70.
        int foundScore = Array.Find(scores, score => score > 70);

        Console.WriteLine($"\n\nFirst Score Greater Than 70: {foundScore}");

        // Length and Rank.
        Console.WriteLine($"Array Length: {scores.Length}");
        Console.WriteLine($"Array Rank: {scores.Rank}");

        // Index from end.
        Console.WriteLine($"Last Element (^1): {scores[^1]}");
        Console.WriteLine($"Second Last Element (^2): {scores[^2]}");

        // Range operations.
        int[] range1 = scores[1..4];
        int[] range2 = scores[..3];
        int[] range3 = scores[3..];

        Console.WriteLine("\nRange 1..4:");

        foreach (int score in range1)
        {
            Console.Write(score + " ");
        }

        Console.WriteLine("\nRange ..3:");

        foreach (int score in range2)
        {
            Console.Write(score + " ");
        }

        Console.WriteLine("\nRange 3..:");

        foreach (int score in range3)
        {
            Console.Write(score + " ");
        }

        // Custom indexer demonstration.
        ScoreBoard board = new ScoreBoard();

        board[0] = 85;
        board[1] = 90;
        board[2] = 75;
        board[3] = 88;
        board[4] = 95;
        board[5] = 80;

        Console.WriteLine("\n\nCUSTOM SCOREBOARD:");

        for (int i = 0; i < 6; i++)
        {
            Console.WriteLine($"Score at index {i}: {board[i]}");
        }
    }
}