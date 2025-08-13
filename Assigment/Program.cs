using Assigment.first_project;
using Assigment.second_project;
using Assigment.third_project;
using System.Drawing;

namespace Assigment
{
    internal class Program
    {
        static void Main(string[] args)
        {

 


            #region first project
            point3D point3D = new point3D(10, 10, 10);

            Console.WriteLine(point3D.ToString());


            Console.Write("enter two points ");

            int p1 = point3D.x = Convert.ToInt32(Console.ReadLine());
            int p2 = point3D.y = Convert.ToInt32(Console.ReadLine());

            if (p1 == p2)
            {
                Console.WriteLine("it work ");
            }




            point3D p = new point3D(10, 20, 30);
            p = (point3D)point3D.Clone();




            point3D[] points =
        {
                new point3D(2, 5, 7),
                new point3D(1, 3, 4),
                new point3D(2, 5, 1),
                new point3D(1, 2, 9),
                new point3D(2, 3, 8)
            };

            Array.Sort(points);

            foreach (var point in points)
            {
                Console.WriteLine(point);
            }


            #endregion


            #region second project 

            mathcaller mathcaller = new mathcaller();


            Console.WriteLine(mathcaller.add(30, 20));
            Console.WriteLine(mathcaller.div(60, 20));
            Console.WriteLine(mathcaller.mul(20, 10));
            Console.WriteLine(mathcaller.sub(100, 50));

            #endregion










            #region third project 





            //PercentageDiscount percentage = new PercentageDiscount(10);
            //percentage.CalculateDiscount(20, 100);



            //Console.Write("Enter your name: ");
            //string name = Console.ReadLine();


            //if (userType == "regular")
            //    user = new RegularUser(name);
            //else if (userType == "premium")
            //    user = new PremiumUser(name);
            //else
            //    user = new GuestUser(name);


            //Console.Write("Enter product price: ");
            //decimal price = decimal.Parse(Console.ReadLine());

            //Console.Write("Enter quantity: ");
            //int quantity = int.Parse(Console.ReadLine());






            #endregion 








        }
    }
}
