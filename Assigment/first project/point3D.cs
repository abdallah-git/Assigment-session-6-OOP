using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment.first_project; 

    internal class point3D : ICloneable, IComparable<point3D>
{








    public int x { get; set; }
    public int y { get; set; }
    public int z { get; set; }



    public point3D(int xx, int yy, int zz)
    {
        x = xx;
        y = yy;
        z = zz;
    }


    public point3D(int xx, int yy) : this(xx, yy, 0)
    {

    }

    public point3D(int yy) : this(0, yy, 0)
    {

    }








    public override string ToString()
    {
        return $"“Point Coordinates: ( {x} , {y} ,{z} ) ";
    }

    public object Clone()
    {
        return new point3D(x, y, z);
    }

    public int CompareTo(point3D? other)
    {
        if (this.x > other.x & this.y > other.y)
            return 1;
        else if (this.x < other.x & this.y < other.y)
            return -1;
        else return 0;
    }
}


