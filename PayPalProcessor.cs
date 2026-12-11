namespace Module1;

public class PayPalProcessor : PaymentProcessor
{
    public PayPalProcessor(decimal amount) : base(amount)
    {
    }

    public override void ProcessPayment()
    {
        Console.WriteLine("Processing PayPal Payment...");

        Console.WriteLine("Checking PayPal login...");
        Console.WriteLine("Validating PayPal account...");

        if (Amount > 0)
        {
            Console.WriteLine("PayPal Payment Successful!");
        }
        else
        {
            Console.WriteLine("Invalid payment amount.");
        }
    }
}
