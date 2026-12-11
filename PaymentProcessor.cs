
namespace Module1;

public abstract class PaymentProcessor
{
    protected decimal Amount { get; set; }

    public PaymentProcessor(decimal amount)
    {
        Amount = amount;
    }

    public abstract void ProcessPayment();

    public void PrintReceipt()
    {
        Console.WriteLine("----- Payment Receipt -----");
        Console.WriteLine($"Amount: ₹{Amount:N2}");
        Console.WriteLine("---------------------------");
    }
}
