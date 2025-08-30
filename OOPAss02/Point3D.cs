using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAss02
{
    internal class Point3D : IComparable <Point3D>, ICloneable
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }

        public Point3D(double x , double y)
        {
            X = x;
            Y = y;
        }
        public Point3D(double x , double y , double z) : this ( x , y)
        {
            Z = z;
           
        }


        public int CompareTo(Point3D pp)
        {
            if (pp == null) return 404;

            int result =X.CompareTo(pp.X);

            if (result == 0)
            {
                result =Y.CompareTo(pp.Y);
            }
            return result;

        }

        public object Clone()
        {
            return new Point3D (X , Y , Z);
        }



        public override string ToString()
        {
            return $"Point Coordinates:({X},{Y},{Z})";
        }
    }
}
