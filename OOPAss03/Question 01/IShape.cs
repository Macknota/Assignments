using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAss03
{
    //Define an interface named IShape with a property Area and
    //a method DisplayShapeInfo.Create two interfaces, ICircle and 
    //IRectangle, that inherit from IShape.
    internal interface IShape
    {
        public double Area { get; }
        public string DisplayShapeInfo();
        
    }
}
