//using System;
//
//class Student
//{
//    // Readonly property: Can be assigned only inside the constructor.
//    public int RollNo { get; }
//
//    // Private fields used to store property values.
//    private string name = string.Empty;
//    private int marks;
//
//    // Property with validation in the setter.
//    public string Name
//    {
//        get
//        {
//            return name;
//        }
//        set
//        {
//            if (string.IsNullOrWhiteSpace(value))
//            {
//                throw new ArgumentException("Name cannot be empty.");
//            }
//
//            name = value;
//        }
//    }
//
//    // Property with validation in the setter.
//    public int Marks
//    {
//        get
//        {
//            return marks;
//        }
//        set
//        {
//            if (value < 0 || value > 100)
//            {
//                throw new ArgumentException("Marks must be between 0 and 100.");
//            }
//
//            marks = value;
//        }
//    }
//
//    // Readonly computed property.
//    public string Grade
//    {
//        get
//        {
//            if (Marks >= 80)
//                return "A";
//            else if (Marks >= 60)
//                return "B";
//            else if (Marks >= 40)
//                return "C";
//            else
//                return "Fail";
//        }
//    }
//
//    // Parameterized constructor.
//    public Student(int rollNo)
//    {
//        RollNo = rollNo;
//    }
//}
//
//class Program
//{
//    static void Main()
//    {
//        // Constructor and object initializer together.
//        Student student = new Student(101)
//        {
//            Name = "Nishant",
//            Marks = 85
//        };
//
//        // String interpolation.
//        Console.WriteLine($"Roll Number : {student.RollNo}");
//        Console.WriteLine($"Name        : {student.Name}");
//        Console.WriteLine($"Marks       : {student.Marks}");
//        Console.WriteLine($"Grade       : {student.Grade}");
//    }
//}

//using System;
//using System.Threading;
//
//// STEP 1: Create the BankAccount class.
//class BankAccount
//{
//    // STEP 2: Private balance field.
//    // Every object starts with Rs. 10,000.
//    private int balance = 10000;
//
//    // STEP 3: Create a shared lock object.
//    // readonly means we cannot replace this lock object later.
//    private readonly object lockObject = new object();
//
//    // STEP 4: Create the Withdraw method.
//    public void Withdraw(int amount)
//    {
//        // STEP 5: Allow only one thread at a time.
//        lock (lockObject)
//        {
//            Console.WriteLine(
//                $"{Thread.CurrentThread.Name} wants to withdraw Rs. {amount}");
//
//            // Check whether sufficient balance is available.
//            if (balance >= amount)
//            {
//                // Deduct the withdrawal amount.
//                balance -= amount;
//
//                Console.WriteLine(
//                    $"{Thread.CurrentThread.Name}: Withdrawal successful!");
//
//                Console.WriteLine(
//                    $"Remaining Balance: Rs. {balance}");
//            }
//            else
//            {
//                Console.WriteLine(
//                    $"{Thread.CurrentThread.Name}: Insufficient balance!");
//
//                Console.WriteLine(
//                    $"Available Balance: Rs. {balance}");
//            }
//        }
//    }
//
//    // STEP 6: Method to retrieve the final balance.
//    public int GetBalance()
//    {
//        lock (lockObject)
//        {
//            return balance;
//        }
//    }
//}
//
//// STEP 7: Main class.
//class Program
//{
//    static void Main()
//    {
//        // Create one shared bank account.
//        BankAccount account = new BankAccount();
//
//        // STEP 8: Create two threads.
//        Thread thread1 = new Thread(
//            () => account.Withdraw(6000));
//
//        Thread thread2 = new Thread(
//            () => account.Withdraw(5000));
//
//        // Give meaningful names to threads.
//        thread1.Name = "Thread 1";
//        thread2.Name = "Thread 2";
//
//        // STEP 9: Start both threads.
//        thread1.Start();
//        thread2.Start();
//
//        // STEP 10: Wait for both threads to finish.
//        thread1.Join();
//        thread2.Join();
//
//        // STEP 11: Display the final balance.
//        Console.WriteLine("\n===== FINAL ACCOUNT DETAILS =====");
//
//        Console.WriteLine(
//            $"Final Balance: Rs. {account.GetBalance()}");
//    }
//}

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
    public static void Main(){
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