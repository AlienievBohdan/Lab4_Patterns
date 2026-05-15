using System;
using System.Collections.Generic;

namespace Lab4_Patterns
{
    public interface IPayment
    {
        void ProcessPayment(string title, double amount);
    }

    public class StripeApi
    {
        public void AuthorizeAndPay(string description, double val)
        {
            Console.WriteLine($"Stripe API: Транзакція '{description}' на суму {val} USD успішна.");
        }
    }

    public class PaymentAdapter : IPayment
    {
        private StripeApi _stripe = new StripeApi();
        public List<(string Title, double Amount)> History = new List<(string, double)>();

        public void ProcessPayment(string title, double amount)
        {
            History.Add((title, amount));
            _stripe.AuthorizeAndPay(title, amount);
        }
    }
}