using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_03
{
    abstract class Feline : Mammal
    {
        public string Breed { get; protected set; }
        protected Feline(string name, double weight, string livingRegion, string breed)
            : base(livingRegion, name, weight)
        {
            Breed = breed;
        }
    }
}
