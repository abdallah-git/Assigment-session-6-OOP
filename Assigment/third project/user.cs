using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment.third_project
{
    internal abstract class User 
    {

        public string? name { get; set; }


        public abstract Discound GetDiscound(); 


    }




    class RegularUser : User
    {


        public override Discound GetDiscound()
        {
            return new PercentageDiscount(5);
        }
           
        
    }


    // class PremiumUser : User
    //{


    //    public override Discount GetDiscount()
    //    {
    //        return new FlatDiscount(100);
    //    }
    //}



     
   
    // GuestUser: No discount is applied  ??????













}
