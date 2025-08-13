using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment.second_project
{
    internal class mathcaller : math
    {
        public override int add(int x, int y)
        {
            return x + y; 
        }

        public override int div(int x, int y)
        {
            return x / y; 
        }

        public override int mul(int x, int y)
        {
            return x * y; 
        }

        public override int sub(int x, int y)
        {
            return x - y; 
        }
    }
}
