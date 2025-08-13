using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment.third_project
{
    internal class PercentageDiscount : Discound
    {

        private decimal percentage;



        public PercentageDiscount(decimal percentage)
        {
            this.percentage = percentage;
            
        }
        public override decimal CalculateDiscount(decimal price, int quantity)
        {


            return price * quantity * (percentage / 100);


        }
    }
}
