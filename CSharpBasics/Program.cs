/*using Assignment1;

Console.WriteLine("===== ASSIGNMENT 1: TYPE CONVERSION =====");

Console.WriteLine("1. Implicit int to long");
Console.WriteLine("2. Explicit double to int");
Console.WriteLine("3. Widening byte to double");
Console.WriteLine("4. Narrowing double to short");
Console.WriteLine("5. Decimal to int");
Console.WriteLine("6. Char to int");
Console.WriteLine("7. Int to char");
Console.WriteLine("8. String to int using Parse");
Console.WriteLine("9. String to double using TryParse");
Console.WriteLine("10. String to bool");

Console.Write("\nEnter question number (1-10): ");

string choice = Console.ReadLine() ?? "";

Console.WriteLine();

switch (choice)
{
    case "1":
        Q01_ImplicitIntToLong.Run();
        break;

    case "2":
        Q02_ExplicitDoubleToInt.Run();
        break;

    case "3":
        Q03_WideningByteToDouble.Run();
        break;

    case "4":
        Q04_NarrowingDoubleToShort.Run();
        break;

    case "5":
        Q05_DecimalToInt.Run();
        break;

    case "6":
        Q06_CharToInt.Run();
        break;

    case "7":
        Q07_IntToChar.Run();
        break;

    case "8":
        Q08_StringToIntParse.Run();
        break;

    case "9":
        Q09_StringToDoubleTryParse.Run();
        break;

    case "10":
        Q10_StringToBool.Run();
        break;

    default:
        Console.WriteLine("Invalid question number.");
        break;
}
*/
/*
using StringPracticals;

StringOperations.Run();
*/
/*
using System;
class Student
{
    public int RollNo{ get; }
    private string name = "";
    public string Name
    {
        get
        {
            return name;
        }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Name cannot be empty");
            }
            name = value;
        }
    }
    private int marks;
    public int Marks
    {
        get
        {
            return marks;
        }
        set
        {
            if(value<0 || value > 100)
            {
                throw new ArgumentException("Marks must be between 0 and 100");
            }
            marks = value;
        }
    }
    public string Grade
    {
        get
        {
            if(Marks >= 80)
                return "A";
            else if(Marks >= 60)
                return "B";
            else if(Marks >= 40)
                return "C";
            else
                return "Fail";
        }
    }

    public Student(int rollNo)
    {
        RollNo = rollNo;
    }
}

class Program
{
    static void Main()
    {
        Q01_StudentProfileSystem.Run();
    }
}
*/
/*
public class BaseNotifier
{
    public void send(string message)
    {
        Console.WriteLine($"Base Send: {message}");
    }

    public virtual void sendAlert(string message)
    {
        Console.WriteLine($"Base Alert: {message}");
    }
}

class SmsNotifier : BaseNotifier
{
    public new void send(string message)
    {
        Console.WriteLine($"Sub Send: {message}");
    }

    public new void send(string message, string number)
    {
        Console.WriteLine($"Sub method Overloading: {message}");
        Console.WriteLine($"Sub method Overloading: {number}");
    }
    public override void sendAlert(string message)
    {
        Console.WriteLine($"Sub Alert: {message}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        BaseNotifier b1 = new BaseNotifier();
        SmsNotifier s1 = new SmsNotifier();

        b1.sendAlert("Base");
        s1.sendAlert("Sub");
        
        s1.send("Sub");
    }
}
*/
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
    void Print()
    {
        Console.WriteLine("OfficePrinter");
    }
    public void Scan()
    {
        
    }
}

class Program
{
    static void Main(string[] args)
    {
        OfficePrinter
    }
}
*/

