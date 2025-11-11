using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_02
{
    class Car : VirtualClass
    {
        public Car(float fuelQuantity, float litersPerKm, float tank)
         : base(fuelQuantity, litersPerKm, tank) { }

        public override void Reful(float liters)
        {
            if(liters <= 0)
            {
                Console.WriteLine("Fuel must be a positive number");
                return;
            }
            if (FuelQuantity + liters > TankCapacity)
            {
                Console.WriteLine($"Cannot fit {liters} fuel in the tank");
                return;
            }

            FuelQuantity += liters; 
        }
        public override void Drive(float distants)
        {
            float effective = LitersPerKm + 0.9f;
            float neededFuel = distants * effective;
            if (FuelQuantity >= neededFuel)
            {
                FuelQuantity = FuelQuantity - neededFuel;
                Console.WriteLine($"Car travelled {distants}");
            }
            else
            {
                Console.WriteLine("Car needs refueling");
            }
        }
    }
}
