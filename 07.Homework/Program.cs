namespace _07.Homework
{
    interface IPayable
    {
        decimal Amount { get; }
        void Pay();
    }

    abstract class Payment : IPayable, IComparable<Payment>
    {
        public decimal Amount { get; set; }

        public static decimal TotalPaid = 0;

        public Payment(decimal amount)
        {
            Amount = amount;
        }

        public abstract void Pay();

        public int CompareTo(Payment other)
        {
            return Amount.CompareTo(other.Amount);
        }
    }

    class CreditCard : Payment
    {
        public CreditCard(decimal amount) : base(amount)
        {
        }

        public override void Pay()
        {
            Console.WriteLine("Paid by Credit Card: " + Amount);
            TotalPaid += Amount;
        }
    }

    class Cash : Payment
    {
        public Cash(decimal amount) : base(amount)
        {
        }

        public override void Pay()
        {
            Console.WriteLine("Paid by Cash: " + Amount);
            TotalPaid += Amount;
        }
    }

    class MobileWallet : Payment
    {
        public MobileWallet(decimal amount) : base(amount)
        {
        }

        public override void Pay()
        {
            Console.WriteLine("Paid by Mobile Wallet: " + Amount);
            TotalPaid += Amount;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Payment[] payments =
       {
            new CreditCard(500),
            new Cash(200),
            new MobileWallet(350),
            new CreditCard(100)
        };

            Array.Sort(payments);

            Console.WriteLine("Payment List:");
            Console.WriteLine();

            foreach (Payment payment in payments)
            {
                payment.Pay();
            }

            Console.WriteLine();
            Console.WriteLine("Total Paid: " + Payment.TotalPaid);

    }
    }
}
