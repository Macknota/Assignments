using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAss01
{
    internal class Hiring_Date
    {

        public int Day { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }

       
        public Hiring_Date(int day , int month , int year)
        {
            if(day <1 || day > 31)
            {
                throw new ArgumentException("Invalid Day");
            }
            else
            {
                Day = day;
            }

            if(month <1 || day > 12)
            {
                throw new ArgumentException("Invalid Month");
            }
            else
            {
                Month = month;
            }

            if(year < 1900 || day > DateTime.Now.Year)
            {
                throw new ArgumentException("Invalid Year");
            }
            else
            {
                Year = year;
            }
        }

        public override string ToString()
        {
            return $"{Day:D2}/{Month:D2}/{Year} ";
        }

    }
}
