using System.Globalization;

namespace task_03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var animals = new List<Animal>();
            string line;

            while ((line = Console.ReadLine()!) != "End")
            {
                var animalInfo = line.Split();
                string type = animalInfo[0];
                Animal animal = null;

                if (type == "Owl")
                {
                    animal = new Owl(animalInfo[1], double.Parse(animalInfo[2], CultureInfo.InvariantCulture), double.Parse(animalInfo[3], CultureInfo.InvariantCulture));
                }
                else if (type == "Hen")
                {
                    animal = new Hen(animalInfo[1], double.Parse(animalInfo[2], CultureInfo.InvariantCulture), double.Parse(animalInfo[3], CultureInfo.InvariantCulture));
                }
                else if (type == "Mouse")
                {
                    animal = new Mouse(animalInfo[1], double.Parse(animalInfo[2], CultureInfo.InvariantCulture), animalInfo[3]);
                }
                else if (type == "Dog")
                {
                    animal = new Dog(animalInfo[1], double.Parse(animalInfo[2], CultureInfo.InvariantCulture), animalInfo[3]);
                }
                else if (type == "Cat")
                {
                    animal = new Cat(animalInfo[1], double.Parse(animalInfo[2], CultureInfo.InvariantCulture), animalInfo[3], animalInfo[4]);
                }
                else if (type == "Tiger")
                {
                    animal = new Tiger(animalInfo[1], double.Parse(animalInfo[2], CultureInfo.InvariantCulture), animalInfo[3], animalInfo[4]);
                }

                var foodInfo = Console.ReadLine()!.Split();
                Food food = null;
                int quantity = int.Parse(foodInfo[1]);
                switch (foodInfo[0])
                {
                    case "Vegetable": food = new Vegetable(quantity); break;
                    case "Fruit": food = new Fruit(quantity); break;
                    case "Meat": food = new Meat(quantity); break;
                    case "Seeds": food = new Seeds(quantity); break;
                }

                animal.MakeSound();
                animal.Eat(food);
                animals.Add(animal);
            }

            foreach (var a in animals)
                Console.WriteLine(a);
        }
    }
}
