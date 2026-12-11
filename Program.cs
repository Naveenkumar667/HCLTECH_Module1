
using System;
using System.Collections.Generic;

namespace Module1;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("===== E-COMMERCE PAYMENT SYSTEM =====");

        // Creating a list using the parent class
        List<PaymentProcessor> payments = new List<PaymentProcessor>();

        // Adding different child class objects
        payments.Add(new CreditCardProcessor(2500));
        payments.Add(new PayPalProcessor(1500));

        // Dynamic Polymorphism
        foreach (PaymentProcessor payment in payments)
        {
            payment.ProcessPayment();

            payment.PrintReceipt();

            Console.WriteLine();
        }

        Console.WriteLine("All payments processed!");
    }
}
