using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_03
{
    class Owl :Bird
    {
        public Owl(string name, double weight, double wingSize) : base(name, weight, wingSize) { }

        public override void MakeSound() { Console.WriteLine("Hoot Hoot"); }

        public override void Eat(Food food)
        {
            if (food is Meat)
            {
                Weight += 0.25 * food.Quantity;
                FoodEaten += food.Quantity;
            }
            else
            {
                Console.WriteLine($"Owl does not eat {food.GetType().Name}!");
            }
        }

        public override string ToString() 
        {
            return $"Owl [{Name}, {WingSize}, {Weight}, {FoodEaten}]";
        }
    }
}
