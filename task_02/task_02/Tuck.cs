using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_02
{
    class Truck : VirtualClass
    {
        public Truck(float fuelQuantity, float litersPerKm, float tank)
         : base(fuelQuantity, litersPerKm, tank) { }
        public override void Reful(float liters)
        {
            if (liters <= 0)
            {
                Console.WriteLine("Fuel must be a positive number");
                return;
            }

            if (FuelQuantity + liters * 0.95f > TankCapacity)
            {
                Console.WriteLine($"Cannot fit {liters} fuel in the tank");
                return;
            }
            FuelQuantity = FuelQuantity + (liters * 0.95f);
        }
        public override void Drive(float distants)
        {
            float effective = LitersPerKm + 1.6f;
            float neededFuel = distants * effective;

            if (FuelQuantity >= neededFuel)
            {
                FuelQuantity -= neededFuel;
                Console.WriteLine($"Truck travelled {distants} km");
            }
            else
            {
                Console.WriteLine("Truck needs refueling");
            }
        }
    }
}
