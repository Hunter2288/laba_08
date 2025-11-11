using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_03
{
    abstract class Animal
    {
        public string Name { get; set; }
        public double Weight { get; set; }
        public int FoodEaten { get; set; }
        public Animal(string name, double weight)
        {
            Name = name;
            Weight = weight;
            FoodEaten =0;
        }
        public abstract void MakeSound();
        public abstract void Eat(Food food);
    }
}
