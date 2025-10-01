using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace AssAD01
{
    internal class Range<T> where T : IComparable<T>
    {
        public T MinValue { get; set; }
        public T MaxValue { get; set; }

        public Range(T minValue, T maxValue)
        {
            MinValue = minValue;
            MaxValue = maxValue;
        }

        public dynamic Length()
        {
            return (dynamic)MaxValue - (dynamic)MinValue;
        }


        public bool IsInRange(T value)
        {
          return value.CompareTo(MinValue) >=0 && value.CompareTo(MaxValue) <=0;
        }


        public int CompareTo(Range<T>? other)
        {
            if (other == null) return 1;
            return this.Length().CompareTo(other.Length());
        }

       





    }
}
