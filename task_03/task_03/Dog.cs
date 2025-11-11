using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_03
{
    class Dog : Mammal
    {
        public Dog(string name, double weight, string livingRegion)
            : base(livingRegion, name, weight) { }

        public override void MakeSound() { Console.WriteLine("Woof!"); }

        public override void Eat(Food food)
        {
            if (food is Meat)
            {
                Weight += 0.40 * food.Quantity;
                FoodEaten += food.Quantity;
            }
            else
            {
                Console.WriteLine($"Dog does not eat {food.GetType().Name}!");
            }
        }

        public override string ToString() 
        { 
            return $"Dog [{Name}, {Weight}, {LivingRegion}, {FoodEaten}]"; 
        }
    }
}
