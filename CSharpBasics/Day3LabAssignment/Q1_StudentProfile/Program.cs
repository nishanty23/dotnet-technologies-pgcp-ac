/*
class Student
{
    private string name = string.Empty;
    private int marks;
    public int RollNo{ get; }
    public Student(int rollNo)
    {
        RollNo = rollNo;
    }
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
    public int Marks
    {
        get
        {
            return marks;
        }
        set
        {
            if (value < 0 || value > 100)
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
}

class Program
{
    static void Main(){
        Student st1 = new Student(101)
        {
            Name = "Nishant",
            Marks = 91
        };
        Console.WriteLine($"Name = {st1.Name}");
        Console.WriteLine($"RollNo = {st1.RollNo}");
        Console.WriteLine($"Marks = {st1.Marks}");
        Console.WriteLine($"Grade = {st1.Grade}");
    }
}
*/