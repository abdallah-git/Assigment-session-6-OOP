using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Assigment.third_project
{ 
    internal abstract class fatDiscount : Discound 
    {
        private decimal flatAmount;

       public fatDiscount ( decimal flatamount ) 
        {
            this.flatAmount = flatamount; 
        }



        public override decimal CalculateDiscount(decimal price, int quantity)
        {
             return flatAmount * Math.Min(quantity, 1); 
        }


    }
}
