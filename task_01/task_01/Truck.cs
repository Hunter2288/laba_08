using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_01
{
    class Truck : VirtualClass
    {
        public Truck(float fuelQuantity, float litersPerKm)
         : base(fuelQuantity, litersPerKm) { }

        public override void Reful(float liters)
        {
            FuelQuantity = FuelQuantity + (liters * 0.95f);
        }
        public override void Drive(float distants)
        {
            float effective = LitersPerKm + 1.6f;
            float neededFuel = distants * effective;
            if (FuelQuantity >= neededFuel)
            {
                FuelQuantity = FuelQuantity - neededFuel;
                Console.WriteLine($"Truck travelled {distants}");
            }
            else
            {
                Console.WriteLine("Truck needs refueling");
            }
        }
    }
}
