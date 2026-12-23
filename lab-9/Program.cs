namespace lab_9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("----------- Question-1 -------------");
            try
            {
                Console.Write("First number: ");
                int number1 = int.Parse(Console.ReadLine());

                Console.Write("Second number: ");
                int number2 = int.Parse(Console.ReadLine());

                int result = number1 / number2;

                Console.WriteLine("Result: " + result);
            }
            catch (FormatException)
            {
                Console.WriteLine("Please enter a valid number.");
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Cannot divide by zero.");
            }
            finally
            {
                Console.WriteLine("Done.");
            }
            Console.WriteLine("------------------------------------");

            Console.WriteLine("----------- Question-2 -------------");
            Product product = new Product("Book", 50);
            Console.WriteLine($"Product: {product.Name} - {product.Price} TL");
            try
            {
                product.Price = -10;
            }
            catch (InvalidPriceException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Console.WriteLine($"Current price: {product.Price} TL");
            Console.WriteLine("------------------------------------");
        }
    }
}
