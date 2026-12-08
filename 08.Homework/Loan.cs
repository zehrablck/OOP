using System.Text;

namespace _08.Homework
{
    class Loan : IComparable<Loan>
    {
        public string Title { get; set; }
        public string Member { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime ReturnDate { get; set; }

        public Loan(string title, string member, DateTime loanDate, DateTime returnDate)
        {
            Title = title;
            Member = member;
            LoanDate = loanDate;
            DueDate = LoanDate.AddDays(14);
            ReturnDate = returnDate;
        }

        public int GetLateDays()
        {
            int lateDays = (ReturnDate - DueDate).Days;

            if (lateDays < 0)
            {
                lateDays = 0;
            }

            return lateDays;
        }

        public decimal GetLateFee()
        {
            return GetLateDays() * 5;
        }

        public string CreateReceipt()
        {
            StringBuilder receipt = new StringBuilder();

            receipt.AppendLine("LIBRARY LOAN RECEIPT");
            receipt.AppendLine($"Member: {Member}");
            receipt.AppendLine($"Book: {Title}");
            receipt.AppendLine($"Loan Date: {LoanDate:dd.MM.yyyy}");
            receipt.AppendLine($"Due Date: {DueDate:dd.MM.yyyy}");
            receipt.AppendLine($"Return Date: {ReturnDate:dd.MM.yyyy}");
            receipt.AppendLine($"Late Days: {GetLateDays()}");
            receipt.AppendLine($"Late Fee: {GetLateFee()} TL");
            receipt.AppendLine("------------------------------");

            return receipt.ToString();
        }

        public int CompareTo(Loan other)
        {
            return DueDate.CompareTo(other.DueDate);
        }
    }
}
