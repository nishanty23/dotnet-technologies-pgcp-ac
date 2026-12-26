/*
interface IPrintable
{
    void Print();
}
interface IScannable : IPrintable
{
    void Scan();
    void Preview()
    {
        Console.WriteLine("Default Preview");
    }
}

class OfficePrinter : IScannable
{
    void IPrintable.Print()
    {
        Console.WriteLine("Printing document...");
    }
    public void Scan()
    {
        Console.WriteLine("Scanning document...");
    }
}

class Program
{
    static void Main()
    {
        OfficePrinter printer = new OfficePrinter();
        IPrintable printable = printer; // Reference to IPrintable
        IScannable scannable = printer; // Reference to IScannable
        printable.Print();
        scannable.Print();
        scannable.Preview();
    }
}
*/