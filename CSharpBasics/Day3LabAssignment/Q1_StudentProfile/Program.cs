using System;

class Student
{
    // Readonly property: Can be assigned only inside the constructor.
    public int RollNo { get; }

    // Private fields used to store property values.
    private string name = string.Empty;
    private int marks;

    // Property with validation in the setter.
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
                throw new ArgumentException("Name cannot be empty.");
            }

            name = value;
        }
    }

    // Property with validation in the setter.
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
                throw new ArgumentException("Marks must be between 0 and 100.");
            }

            marks = value;
        }
    }

    // Readonly computed property.
    public string Grade
    {
        get
        {
            if (Marks >= 80)
                return "A";
            else if (Marks >= 60)
                return "B";
            else if (Marks >= 40)
                return "C";
            else
                return "Fail";
        }
    }

    // Parameterized constructor.
    public Student(int rollNo)
    {
        RollNo = rollNo;
    }
}

class Program
{
    static void Main()
    {
        // Constructor and object initializer together.
        Student student = new Student(101)
        {
            Name = "Nishant",
            Marks = 85
        };

        // String interpolation.
        Console.WriteLine($"Roll Number : {student.RollNo}");
        Console.WriteLine($"Name        : {student.Name}");
        Console.WriteLine($"Marks       : {student.Marks}");
        Console.WriteLine($"Grade       : {student.Grade}");
    }
}