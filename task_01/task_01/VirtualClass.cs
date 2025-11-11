
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace task_01
{
    abstract class VirtualClass
    {

        public float FuelQuantity { get; set; }
        public float LitersPerKm { get; set; }
        public VirtualClass(float fuelQuantity, float litersPerKm)
        {
            FuelQuantity = fuelQuantity;
            LitersPerKm = litersPerKm;
        }
        virtual public void Reful(float liters){}
        virtual public void Drive(float distants) {}
    }
}
