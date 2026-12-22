using System;
using System.Collections.Generic;
using System.Text;

namespace _09.Homework
{
    internal class Account
    {
        public string Owner { get; set; }
        public decimal Balance { get; private set; }
        public DateTime OpenedOn { get; private set; }

        private List<Transaction> transactions = new List<Transaction>();

        public Account(string owner)
        {
            Owner = owner;
            Balance = 0;
            OpenedOn = DateTime.Now;
        }

        public void Deposit(decimal amount)
        {
            try
            {
                if (amount <= 0)
                {
                    throw new ArgumentOutOfRangeException(
                        "amount", "Amount must be greater than zero.");
                }

                Balance += amount;

                transactions.Add(new Transaction("Deposit", amount));

                Console.WriteLine("Money deposited successfully.");
                Console.WriteLine($"New Balance: {Balance}");
            }
            finally
            {
                Console.WriteLine("Transaction finished.");
            }
        }

        public void Withdraw(decimal amount)
        {
            try
            {
                if (amount <= 0)
                {
                    throw new ArgumentOutOfRangeException(
                        "amount", "Amount must be greater than zero.");
                }

                if (amount > Balance)
                {
                    throw new InsufficientBalanceException(
                        "Insufficient balance!");
                }

                Balance -= amount;

                transactions.Add(new Transaction("Withdraw", amount));

                Console.WriteLine("Money withdrawn successfully.");
                Console.WriteLine($"New Balance: {Balance}");
            }
            finally
            {
                Console.WriteLine("Transaction finished.");
            }
        }

        public void ShowStatement()
        {
            Console.WriteLine("\n--- Transaction Statement ---");

            if (transactions.Count == 0)
            {
                Console.WriteLine("No transactions found.");
            }

            foreach (Transaction transaction in transactions)
            {
                Console.WriteLine(
                    $"{transaction.Type} - {transaction.Amount} - " +
                    $"{transaction.Date:dd.MM.yyyy HH:mm}");
            }

            Console.WriteLine($"Current Balance: {Balance}");
        }

        public void ShowAccountInfo()
        {
            Console.WriteLine("\n--- Account Information ---");
            Console.WriteLine($"Owner: {Owner}");
            Console.WriteLine($"Balance: {Balance}");
            Console.WriteLine($"Opened On: {OpenedOn:dd.MM.yyyy HH:mm}");

            TimeSpan duration = DateTime.Now - OpenedOn;

            Console.WriteLine($"Account has been open for {duration.Days} days.");
        }
    }
}
