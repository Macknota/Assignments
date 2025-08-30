using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAss01
{
    enum Security_privileges
    {
        Guest,
        Developer,
        Secretary,
        DBA
    }
    internal class Employees
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public Security_privileges Security_level { get; set; }
        public decimal Salary { get; set; }
        public Hiring_Date hiring_Date { get; set; }
        private char gender;
        public char Gender
        {
            get { return gender; }
            set
            {
                if (char.ToUpper(value) == 'M' || char.ToUpper(value) == 'F')
                {
                    gender = char.ToUpper(value);
                }
                else
                {
                    throw new ArgumentException("Gender Must be 'M' or 'F' only.");
                }

            }
        }
        
    
        public Employees (int id , string name , Security_privileges security_level , int salary , Hiring_Date _hiring_Date, char gender)
        {
            Id = id;
            Name = name;
            Security_level = security_level;
            Salary = salary;
            Gender = gender;
            hiring_Date = _hiring_Date;
        }




        public override string ToString()
        {
            return $"ID:{Id}, Name:{Name} , " +
                $"Security:{Security_level} , Salary:{string.Format("{0:C}",Salary)} ," +
                $"Hiring Date:{hiring_Date}";
        }


    }
}
