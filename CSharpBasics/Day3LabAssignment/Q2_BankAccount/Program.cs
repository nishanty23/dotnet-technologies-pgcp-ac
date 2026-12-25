/*
class BankAccount
{
    private static int totalAccounts = 0;
    public static string BankName{ get; private set; }
    static BankAccount()
    {
        BankName = "SBI";
        Console.WriteLine("Static constructor executed.");
    }
    public BankAccount()
    {
        totalAccounts++;
    }
    public static void ShowBankSummary()
    {
        Console.WriteLine($"BankName : {BankName}");
        Console.WriteLine($"totalAccounts : {totalAccounts}");
    }
}

class Program
{
    static void Main()
    {
        BankAccount account1 = new BankAccount();
        BankAccount account2 = new BankAccount();
        BankAccount account3 = new BankAccount();
        BankAccount.ShowBankSummary();
        static double CalculateSimpleInterest(double principal, double rate, int years)
        {
            return ((principal*rate*years)/100);
        }
        double interest = CalculateSimpleInterest(1000, 8, 8);
        Console.WriteLine($"Interest : {interest}");
    }
}
*/