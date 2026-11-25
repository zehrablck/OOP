namespace lab_6
{
    internal class Program
    {
        public class Animal
        {
            public string Name;
            public int Age;

            public void Eat()
            {
                Console.WriteLine($"{Name} is eating.");
            }
        }
        public class Dog : Animal
        {
            public string Breed;

            public void Fetch()
            {
                Console.WriteLine($"{Name} brings the ball back!");
            }
        }
        static void Main(string[] args)
        {
            Dog dog = new Dog
            {
                Name = "Karabas",
                Age = 3,
                Breed = "Kangal"
            };

            dog.Eat();
            dog.Fetch();
            Console.WriteLine($"{dog.Name} ({dog.Breed}), {dog.Age} years old");
        }
    }
}
