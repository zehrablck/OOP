namespace lab_7
{
    abstract class Shape : IComparable<Shape>
    {
        public string Name;

        public Shape(string shapeName)
        {
            Name = shapeName;
        }

        public abstract double Area();

        public void Print()
        {
            Console.WriteLine($"{Name}: {Area():F2}");
        }
        public int CompareTo(Shape other)
        {
            return Area().CompareTo(other.Area());

        }
    }
}
