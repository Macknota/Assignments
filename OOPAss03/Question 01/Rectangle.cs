using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAss03
{
    internal class Rectangle : IRectangle
    {
        public double Height { get; set; }
        public double Width { get; set; }
        public double Area => Height * Width;

        public Rectangle(double height , double width)
        {
            Height = height;
            Width = width;
        }

        public string DisplayShapeInfo()
        {
            return ($"Rectangle with width {Width}, height {Height} , Area = {Area:f2}");
        }
    }
}
