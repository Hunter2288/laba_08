using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_03
{
    class Mouse : Mammal
    {
        public Mouse(string name, double weight, string livingRegion)
            : base(livingRegion, name, weight) { }

        public override void MakeSound() { Console.WriteLine("Squeak"); }

        public override void Eat(Food food)
        {
            if (food is Vegetable || food is Fruit)
            {
                Weight += 0.10 * food.Quantity;
                FoodEaten += food.Quantity;
            }
            else
            {
                Console.WriteLine($"Mouse does not eat {food.GetType().Name}!");
            }
        }

        public override string ToString() 
        { 
           return $"Mouse [{Name}, {Weight}, {LivingRegion}, {FoodEaten}]";
        } 
    }

}
