using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment.third_project
{
    internal abstract class Discound
    {

        public string? name { get; set; }


        public abstract decimal CalculateDiscount(decimal price, int quantity); 







    }
}
