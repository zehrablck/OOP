namespace lab_6._3
{
    internal class Program
    {
        public class Animal
        {
            public string Name { get; set; }
            public int Age { get; set; }

            public Animal(string name, int age)
            {
                Name = name;
                Age = age;
            }

            public virtual void MakeSound()
            {
                Console.WriteLine("Some sound");
            }
        }
        public class Dog : Animal
        {
            public string Breed { get; set; }

            public Dog(string dogName, int dogAge, string breed) : base(dogName, dogAge)
            {
                Breed = breed;
            }

            public override void MakeSound()
            {
                Console.WriteLine($"{Name}: Woof!");
            }
        }
        public class Cat : Animal
        {
            public Cat(string catName, int catAge) : base(catName, catAge)
            {
            }

            public override void MakeSound()
            {
                Console.WriteLine($"{Name}: Meow!");
            }
        }
        static void Main(string[] args)
        {
            Animal[] animals = new Animal[]
        {
            new Dog("Karabaş", 3, "Kangal"),
            new Cat("Tekir", 2)
        };

            Console.WriteLine("Stage B (virtual/override):");
            foreach (Animal animal in animals)
            {
                animal.MakeSound();
            }
        }
    }
}
