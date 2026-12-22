namespace _09.Homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter account owner's name: ");
            string owner = Console.ReadLine();

            Account account = new Account(owner);

            int choice = -1;

            while (choice != 0)
            {
                Console.WriteLine("\n----- BANK ACCOUNT MENU -----");
                Console.WriteLine("1. Deposit");
                Console.WriteLine("2. Withdraw");
                Console.WriteLine("3. Statement");
                Console.WriteLine("4. Account Information");
                Console.WriteLine("0. Exit");

                Console.Write("Enter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                    choice = -1;
                    continue;
                }

                try
                {
                    switch (choice)
                    {
                        case 1:
                            Console.Write("Enter deposit amount: ");

                            if (decimal.TryParse(Console.ReadLine(), out decimal depositAmount))
                            {
                                account.Deposit(depositAmount);
                            }
                            else
                            {
                                Console.WriteLine("Invalid amount.");
                            }
                            break;

                        case 2:
                            Console.Write("Enter withdrawal amount: ");

                            if (decimal.TryParse(Console.ReadLine(), out decimal withdrawAmount))
                            {
                                account.Withdraw(withdrawAmount);
                            }
                            else
                            {
                                Console.WriteLine("Invalid amount.");
                            }
                            break;

                        case 3:
                            account.ShowStatement();
                            break;

                        case 4:
                            account.ShowAccountInfo();
                            break;

                        case 0:
                            Console.WriteLine("Goodbye!");
                            break;

                        default:
                            Console.WriteLine("Invalid choice. Try again.");
                            break;
                    }
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
                catch (InsufficientBalanceException ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
    }
    }
}
