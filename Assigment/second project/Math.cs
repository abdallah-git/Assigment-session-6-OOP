using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment.second_project
{
    internal abstract class math
    {
        public int X { get; set; } 
        public int Y { get; set; } 

        public abstract int add(int x, int y);

        public abstract int sub(int x, int y);

        public abstract int mul(int x, int y);

        public abstract int div(int x, int y); 



    }
}
