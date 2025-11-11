using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_02
{
    class VirtualClass
    {
        public float FuelQuantity { get; set; }
        public float LitersPerKm { get; set; }
        public float TankCapacity { get; set; }
        public VirtualClass(float fuelQuantity, float litersPerKm, float tankCapacity)
        {
            FuelQuantity = fuelQuantity;
            LitersPerKm = litersPerKm;
            TankCapacity = tankCapacity;
        }
        virtual public void Reful(float liters) { }
        virtual public void Drive(float distants) { }
    }
}
