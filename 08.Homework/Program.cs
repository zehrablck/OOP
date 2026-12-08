using System.Globalization;

namespace _08.Homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Loan> loans = new List<Loan>();

            Console.Write("How many loans do you want to enter? ");
            int count = int.Parse(Console.ReadLine());

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine("\nLoan " + (i + 1));

                Console.Write("Member Name: ");
                string member = Console.ReadLine().Trim();

                Console.Write("Book Title: ");
                string title = Console.ReadLine().Trim();

                Console.Write("Book Code: ");
                string bookCode = Console.ReadLine().Trim();

                if (bookCode.StartsWith("LIB-") == false)
                {
                    Console.WriteLine("Invalid book code!");
                    i--;
                    continue;
                }

                string[] parts = bookCode.Split('-');

                if (parts.Length != 3)
                {
                    Console.WriteLine("Book code must have 3 parts!");
                    i--;
                    continue;
                }

                Console.Write("Return Date (dd.MM.yyyy): ");
                string returnDateText = Console.ReadLine();

                DateTime returnDate;

                while (!DateTime.TryParseExact(
                    returnDateText,
                    "dd.MM.yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out returnDate))
                {
                    Console.Write("Invalid date! Enter again: ");
                    returnDateText = Console.ReadLine();
                }

                DateTime loanDate = DateTime.Today;

                Loan loan = new Loan(title, member, loanDate, returnDate);

                loans.Add(loan);
            }

            loans.Sort();
            Console.WriteLine();
            Console.WriteLine("----- ALL LOAN RECEIPTS -----");
            Console.WriteLine();
            foreach (Loan loan in loans)
            {
                Console.WriteLine(loan.CreateReceipt());
            }
        }
    }
}
