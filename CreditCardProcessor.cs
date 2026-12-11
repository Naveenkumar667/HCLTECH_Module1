namespace Module1;

public class CreditCardProcessor : PaymentProcessor
{
    public CreditCardProcessor(decimal amount) : base(amount)
    {
    }

    public override void ProcessPayment()
    {
        Console.WriteLine("Processing Credit Card Payment...");

        Console.WriteLine("Validating card details...");
        Console.WriteLine("Checking card authorization...");

        if (Amount > 0)
        {
            Console.WriteLine("Credit Card Payment Successful!");
        }
        else
        {
            Console.WriteLine("Invalid payment amount.");
        }
    }
}
