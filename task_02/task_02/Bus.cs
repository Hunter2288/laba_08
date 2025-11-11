using System;

namespace task_02
{
    class Bus : VirtualClass
    {
        public Bus(float fuelQuantity, float litersPerKm, float tank)
            : base(fuelQuantity, litersPerKm, tank) { }

        public override void Reful(float liters)
        {
            if (liters <= 0)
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
        public void Drive(float distance, bool hasPeople)
        {
            float effective = LitersPerKm;
            if (hasPeople)
                effective += 1.4f;

            float neededFuel = distance * effective;

            if (FuelQuantity >= neededFuel)
            {
                FuelQuantity -= neededFuel;
                Console.WriteLine($"Bus travelled {distance} km");
            }
            else
            {
                Console.WriteLine("Bus needs refueling");
            }
        }
    }
}
