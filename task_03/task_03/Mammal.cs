using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_03
{
    abstract class Mammal : Animal
    {
        public string LivingRegion { get;  set;}
        public Mammal(string livingRegion, string name, double weight): base(name,weight)
        {
            LivingRegion = livingRegion;
        }
    }
}
