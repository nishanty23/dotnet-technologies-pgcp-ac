/*
abstract class Shape
{
    protected string Name{ get; set; }
    public abstract double CalculateArea();
}

class Rectangle : Shape
{
    private double length;
    private double breadth;
    public Rectangle(double length, double breadth)
    {
        Name = "Rectangle";
        this.length = length;
        this.breadth = breadth;
    }
    public override double CalculateArea()
    {
        return length * breadth;
    }
}

class Circle : Shape
{
    private double radius;
    public Circle(double radius)
    {
        Name = "Circle";
        this.radius = radius;
    }
    public sealed override double CalculateArea()
    {
        return Math.PI * radius * radius;
    }
}

class Program
{
    static void Main()
    {
        Shape shape1 = new Rectangle(50, 2);
        Shape shape2 = new Circle(10);
        Console.WriteLine($"Rectangle Area : {shape1.CalculateArea():F2}");
        Console.WriteLine($"Circle Area : {shape2.CalculateArea():F2}");
    }
}
*/