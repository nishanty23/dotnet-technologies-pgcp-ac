/*
enum Operation
{
    Add = 1,
    Subtract,
    Multiply
}

struct Vector2D
{
    public double X{ get; set; }
    public double Y{ get; set; }
    public Vector2D(double x, double y)
    {
        X = x;
        Y = y;
    }
    public static Vector2D operator +(Vector2D v1, Vector2D v2)
    {
        return new Vector2D(v1.X + v2.X, v1.Y + v2.Y);
    }
}

class Program
{
    static void TryCalculate(
        int a,
        int b,
        ref int callCount,
        out int? result)
    {
        callCount++;
        if(b == 0)
        {
            result = null;
            return;
        }
        result = a/b;
    }
    static void Main()
    {
        Operation operation = Operation.Add;

        Console.WriteLine($"Selected Operation: {operation}");
        Console.WriteLine($"Operation Value: {(int) operation}");
        
        Vector2D v1 = new Vector2D(10, 20);
        Vector2D v2 = new Vector2D(5, 8);
        Vector2D sum = v1 + v2;
        
        Console.WriteLine($"Vector Sum: ({sum.X}, {sum.Y})");

        int callCount = 0;
        int? result;
        
    }
}
*/