namespace lab_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Shape[] shapes =
        {
            new Rect(3, 4),
            new Circle(1),
            new Rect(2, 2)
        };

            foreach (Shape s in shapes)
            {
                s.Print();
            }

            Console.WriteLine("--------------------");

            foreach (Shape s in shapes)
            {
                if (s is IResizable r)
                    r.Scale(2);
            }

            Console.WriteLine("After scaling:");
            foreach (Shape s in shapes)
                s.Print();

            Console.WriteLine("--------------------");

            Array.Sort(shapes);

            Console.WriteLine("Sorted by area:");
            foreach (Shape s in shapes)
                s.Print();
        }
        
    }
}
