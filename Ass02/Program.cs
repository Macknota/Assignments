using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace Ass02
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region 1-	Write a program that allows the user to enter a number then print it.
            Console.WriteLine("Enter Your Number :");
            int x;
            x = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("The Entered Number :" + x);
            #endregion

            #region 2-	Write C# program that converts a string to an integer,
            //but the string contains non-numeric characters
            //. And mention what will happen 

            Console.WriteLine("Enter Your String" );
            string z; 
            z = Console.ReadLine();
            int y;
            try
            {
                y = Convert.ToInt32(z);
                Console.WriteLine("The converted int :" + y);
            }
            catch (FormatException)
            {
                Console.WriteLine("Cannot Convert To int");
            }
            // FormatException will occur This happens because the srring is not in a valid numeric format.
            #endregion

            #region 3-	Write C# program that Perform a simple arithmetic operation with 
            //floating-point numbers And mention what will happen
            double t = 14.9889;
            double r = 17.45678;
            double k = t + r;
            Console.WriteLine(k);
            // The program will successfully perform the arithmetic operation
            #endregion

            #region 4-	Write C# program that Extract a substring from a given string.

            Console.WriteLine("Enter Your String : ");
            string word =  Console.ReadLine();
            Console.WriteLine("Enter The Starting Index : ");
            int i = Convert.ToInt32(Console.ReadLine());
            string result = word.Substring(i);
            Console.WriteLine(result);
            #endregion

            #region 5-	Write C# program that Assigning one value type variable to another and
            //modifying the value of one variable and mention what will happen
            int a1 = 55, a2 = 66;
            Console.WriteLine("Before Assigning a1 : " + a1 + "  a2 : " + a2);
            a1 = a2;
            Console.WriteLine("After Assigning a1 : " + a1 + "  a2 : " + a2);
            a1 = 74;
            Console.WriteLine("After modifying a1 : " + a1 + "  a2 : " + a2);
            //When assigning one value type variable to another , the value is copied , and modifying one variable does not affect the other.
            #endregion


            #region 6-	Write C# program that Assigning one reference type variable to another 
            //and modifying the object through one variable and mention what will happen
              

            pepole p1 = new pepole();
            p1.Name = "adel";
            pepole p2 = new pepole();
            p2.Name = "Magdy";

            Console.WriteLine("Before Assigning p1 : " + p1.Name + "  p2 : " + p2.Name);
            p1 = p2;
            Console.WriteLine("After Assigning p1 : " + p1.Name + "  p2 : " + p2.Name);
            p1.Name = "Macknota";
            Console.WriteLine("After modifying p1 : " + p1.Name + "  p2 : " + p2.Name);
            //When assigning one reference type variable to another , both variables point to the same object in memory.any change will reflect on the other.
            #endregion


            #region 7-	Write C# program that take two string variables and print them as one variable 
            Console.WriteLine("Enter your frist String : ");
            string f1 = Console.ReadLine();
            Console.WriteLine("Enter your Second String : ");
            string f2 = Console.ReadLine();
            string Result = f1 + f2;
            Console.WriteLine(Result);
            #endregion


            #region 8-	Which of the following statements is correct about the C#.NET code snippet given below?

            int d;
            d = Convert.ToInt32(!(30 < 20));

            //Answer is : b)	A value 1 will be assigned to d.
            #endregion

            #region 9-	Which of the following is the correct output for the C# code given below?

            Console.WriteLine(13 / 2 + " " + 13 % 2);
            //Answer is :  6.5 1

            #endregion

            #region 10     -What will be the output of the C# code given below?

            int num = 1, z = 5;

            if (!(num <= 0))
                Console.WriteLine(++num + z++ + " " + ++z);
            else
                Console.WriteLine(--num + z-- + " " + --z);
            //Answer is :  d)	7 7


            #endregion

        }

    }
}
