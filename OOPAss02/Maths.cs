using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAss02
{
    internal class Maths
    {

        //Define Class Maths that has four methods: Add, Subtract, Multiply, 
        //    and Divide, each of them takes two parameters.Call each method in Main().
        public static double X { get; set; }
        public static double Y { get; set; }


        public static double Add(double x , double y)
        {
            X=x;
            Y=y;
            return X + Y;
        }
        public static double Subtract(double x , double y)
        {
            X=x;
            Y=y;
            return X - Y;
        }
        public static double Multiply(double x , double y)
        {
            X=x;
            Y=y;
            return X * Y;
        }
        public static double Divide(double x , double y)
        {
            X=x;
            Y=y;
            return X / Y;
        }
          
    }
}
