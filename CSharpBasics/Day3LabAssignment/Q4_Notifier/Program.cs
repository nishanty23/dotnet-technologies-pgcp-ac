/*
class BaseNotifier
{
    public void Send(string message)
    {
        Console.WriteLine($"Base Send: {message}");
    }
    public virtual void SendAlert(string message)
    {
        Console.WriteLine($"Base send alert: {message}");
    }
}

class SmsNotifier : BaseNotifier
{
    public new void Send(string message)
    {
        Console.WriteLine($"derived send: {message}");
    }
    public override void SendAlert(string message)
    {
        Console.WriteLine($"derived send alert: {message}");
    }
    public void Send(string message, string phoneNumber)
    {
        Console.WriteLine($"derived send overload: {message} {phoneNumber}");
    }
}

class Program
{
    static void Main()
    {
        SmsNotifier sms1 = new SmsNotifier();
        BaseNotifier sms2 = sms1;
        Console.WriteLine("Using Derived(SmsNotifier) reference: ");
        sms1.Send("Hello");
        sms1.Send("Your OTP is 1234", "9876543210");
        sms1.SendAlert("Important notification");

        Console.WriteLine("\nUsing BaseNotifier reference:");

        sms2.Send("Hello");
        sms2.SendAlert("Important notification");

        // notifier.Send("Hello", "9876543210");
        // This does not compile because the BaseNotifier
        // reference does not expose this overloaded method.
    }
}
*/