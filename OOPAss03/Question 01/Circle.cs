using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAss03
{
    internal class Circle : ICircle
    {
        public double Radius { get; set; }
        public double Area => Math.PI * Radius*Radius;
        public Circle(double radius)
        {
            Radius = radius;
        }
        public string DisplayShapeInfo()
        {
            return ($"Circle with radius {Radius}, Area= {Area:f2}");
        }
    }
}
