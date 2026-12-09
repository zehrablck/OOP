using System.Globalization;
using System.Text;

namespace lab_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("----QUESTİON-1----");
            string name = "   ece   ";
            name = name.Trim();

            string file = "INVOICE_01.PDF";
            bool isPdf = file.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase);

            DateTime exam = new DateTime(2026, 12, 7, 14, 30, 0);
            exam = exam.AddDays(7);

            Console.WriteLine($"[{name}] | PDF: {isPdf} | Exam: {exam:dd.MM.yyyy HH:mm}");

            Console.WriteLine("------------------------------------------");

            Console.WriteLine("----QUESTİON-2----");

            Console.OutputEncoding = Encoding.UTF8;

            string[] rows =
            {
                  " ali yilmaz ; 85.5 ; ceng ",
                  "ECE kaya ; 92.0 ; se ",
                  " ; 70.0 ; ceng ",
                  "ismail demir ; 78.25 ; eee "
            };

            CultureInfo tr = new CultureInfo("tr-TR");
            StringBuilder sb = new StringBuilder();

            double sum = 0;
            int count = 0;

            foreach (string row in rows)
            {
                string[] parts = row.Split(';');
                if (parts.Length != 3)
                {
                    continue;
                }
                string name1 = parts[0].Trim();
                string rawScore = parts[1].Trim();
                string dept = parts[2].Trim();

                if (string.IsNullOrWhiteSpace(name1))
                {
                    continue;
                }
                string fullName = tr.TextInfo.ToTitleCase(name1.ToLower(tr));
                dept = dept.ToUpperInvariant();

                if (!double.TryParse(rawScore, NumberStyles.Any, CultureInfo.InvariantCulture, out double score))
                {
                    continue;
                }

                sb.AppendLine($"{fullName} | {dept} | Score: {score.ToString("F2", CultureInfo.InvariantCulture)}");
                sum += score;
                count++;
            }

            double avg = count > 0 ? sum / count : 0;
            sb.AppendLine($"Average: {avg.ToString("F2", CultureInfo.InvariantCulture)}");

            Console.WriteLine(sb.ToString());

            Console.WriteLine("------------------------------------------");

            Console.WriteLine("----QUESTİON-3----");

            Console.Write("Course: ");
            string course = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();

            Console.Write("Exam date (dd.MM.yyyy): ");
            string input = (Console.ReadLine() ?? "").Trim();

            if (!DateTime.TryParseExact(input, "dd.MM.yyyy", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime examDate))
            {
                Console.WriteLine("Invalid date!");
                return;
            }

            TimeSpan left = examDate - DateTime.Today;

            if (left.Days < 0)
            {
                Console.WriteLine("Exam already passed!");
                return;
            }

            if (examDate.DayOfWeek == DayOfWeek.Saturday || examDate.DayOfWeek == DayOfWeek.Sunday)
            {
                Console.WriteLine("Weekend exam!");
            }

            string iso = examDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            string turkish = examDate.ToString("d MMMM yyyy dddd", tr);

            Console.WriteLine($"{course} -> {iso} ({turkish})");
            Console.WriteLine($"Days left: {left.Days} ({left.TotalHours} hours)");

            Console.WriteLine("------------------------------------------");
        }
    }
}
