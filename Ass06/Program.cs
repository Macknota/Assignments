using System.Buffers.Text;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Reflection.Metadata;
using System.Threading.Channels;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Ass06
{
    internal class Program
    {
        #region 1-Explain the difference between passing(Value type parameters) 
        //by value and by reference then write a suitable c# example.


        /*      passing(Value type parameters)
          1- By value
                *You Send a Copy of the variable to the method.
                *The original value doesn't change.
                *Think of it like sending a photo of the variable.
                
          2- By reference
                *You Send the actual variable (not a copy).
                *The original value can change inside the method.
                *Think of it like giving the method direct access to your variable.
                *The method receives the memory address of the original variable.
         */

        static void PassingValueTypeByValue(int x )
        {
            x = x + 5;
            Console.WriteLine($"The number after increased by value (in the function) : {x} ");
        }
        static void PassingValueTypeByReference(ref int x)
        {
            x = x + 5;
            Console.WriteLine($"The number after increased by reference (in the function) : {x} ");
        }



        #endregion



        #region 2-Explain the difference between passing(Reference type parameters) 
        //by value and by reference then write a suitable c# example.

        /*      passing(Reference type parameters)
       1- By value (Default)
             *You Send a Copy of the reference (the address).
             *So you can change the content of the object inside the method.
             *But if you try to assign a new object, the original reference won't be affected. 

       2- By reference
             *You pass the actual reference itself.
             *You can modify the content and also repalce the object completely, and the change will affect the original.
         */

        static void ModifyArrayByValue(int[] arr)
        {
            arr[0] = 100;
            arr = new int[3];
            arr[0] = 999;
        }
        static void ModifyArrayByRef(ref int[] arr)
        {
            arr[0] = 100;
            arr = new int[3];
            arr[0] = 555;
        }


        #endregion



        #region 3-Write a c# Function that accept 4 parameters from 
        //user and return result of summation and subtracting of two numbers
        static (int, int) SumNumbers(int Num01, int Num02, int Num03, int Num04)
        {

            int Sum = Num01 + Num02;
            int Sub = Num03 - Num04;
            return (Sum, Sub);
        }
        #endregion



        #region 4- Write a program in C# Sharp to create a function
        //to calculate the sum of the individual digits of a given number.
        static int Sumofdidits()
        {
            int sum = 0;
            Console.Write("Enter Number : ");
            string number = Console.ReadLine();
            foreach (char c in number)
            {
                sum += int.Parse(c.ToString());
            }
            return sum;
        }
        #endregion



        #region 5-Create a function named "IsPrime",
        //which receives an integer number and retuns true if it is prime, or false if it is not:
        static bool IsPrime(int Num)
        {
            if (Num <= 1)
                return false;

            for (int i = 2; i <= Math.Sqrt(Num); i++)
            {
                if (Num % i == 0)
                    return false;
            }
            return true;
        }
        #endregion



        #region 6-Create a function named MinMaxArray, to return the 
        //minimum and maximum values stored in an array, using reference parameters

        static void MinMaxArray(int size, int[] arr, ref int Max, ref int Min)
        {

            Max = arr[0];
            Min = arr[0];
            for (int i = 0; i < arr.Length; i++)
            {
                if (Max < arr[i])
                {
                    Max = arr[i];
                }
                if (Min > arr[i])
                {
                    Min = arr[i];
                }
            }
        }
        #endregion



        #region 7-Create an iterative(non-recursive) function to calculate 
        //the factorial of the number specified as parameter

        static int Factorial(int x)
        {
            int Result = 1;
            for (int i = 1; i <= x; i++)
            {
                Result *= i;
            }
            return Result;
        }
        #endregion



        #region 8-Create a function named "ChangeChar" to modify a letter 
        //in a certain position(0 based) of a string, replacing it with a different letter

        static string ChangeChar(string target, int position, char newchar)
        {
            if (position < 0 || position > target.Length)
            {
                return "Invalid position";
            }
            char[] letters = target.ToCharArray();
            letters[position] = newchar;
            return new string(letters);
        }
        #endregion


        //Entry Point
        static void Main(string[] args)
        {
            #region 1-Explain the difference between passing(Value type parameters) 
            //by value and by reference then write a suitable c# example.

            Console.WriteLine("-------------Passing Value Type Parameters-----------");
            int x = 5;
            Console.WriteLine($"Original number before increased by value : {x}");
            PassingValueTypeByValue(x);
            Console.WriteLine($"Original number after increased by value : {x}");

            Console.WriteLine();

            Console.WriteLine($"Original number before increased by reference : {x}");
            PassingValueTypeByReference(ref x);
            Console.WriteLine($"Original number after increased by reference : {x}");
            #endregion


            #region 2-Explain the difference between passing(Reference type parameters) 
            //by value and by reference then write a suitable c# example.
            Console.WriteLine("=========================================");

            Console.WriteLine("-------------Passing Reference Type Parameters-----------");

            int[] numbers = { 1, 5, 6, 8, 9, 7 };
            Console.WriteLine("Original value : " + numbers[0]);

            ModifyArrayByValue(numbers);
            Console.WriteLine("After Modified by value : " + numbers[0]);

            ModifyArrayByRef(ref numbers);
            Console.WriteLine("After Modified by ref : " + numbers[0]);
            Console.WriteLine("=========================================");
            #endregion


            #region 3-Write a c# Function that accept 4 parameters from 
            //user and return result of summation and subtracting of two numbers
            Console.Write("Enter Num1 :");
            int Num01 = int.Parse(Console.ReadLine());
            Console.Write("Enter Num2 :");
            int Num02 = int.Parse(Console.ReadLine());
            Console.Write("Enter Num3 :");
            int Num03 = int.Parse(Console.ReadLine());
            Console.Write("Enter Num4 :");
            int Num04 = int.Parse(Console.ReadLine());

            (int sum, int sub) = SumNumbers(Num01, Num02, Num03, Num04);
            Console.WriteLine($"Sum of first two numbers {Num01} + {Num02} : {sum} ");
            Console.WriteLine($"Difference of last two numbers {Num03} - {Num04} : {sub} ");
            Console.WriteLine("=========================================");

            #endregion


            #region 4- Write a program in C# Sharp to create a function
            //to calculate the sum of the individual digits of a given number.
            int sum22 = Sumofdidits();
            Console.WriteLine($"The sum of the digits of the number : {sum22} ");
            Console.WriteLine("=========================================");

            #endregion


            #region 5-Create a function named "IsPrime",
            //which receives an integer number and retuns true if it is prime, or false if it is not:
            Console.Write("Enter Number : ");
            int A = int.Parse(Console.ReadLine());
            if (IsPrime(A))
            {
                Console.WriteLine($"{A} is a prime number ");
            }
            else
            {
                Console.WriteLine($"{A} is not a prime number ");

            }
            Console.WriteLine("=========================================");

            #endregion



            #region 6-Create a function named MinMaxArray, to return the 
            //minimum and maximum values stored in an array, using reference parameters
            Console.Write("Enter the size of array : ");
            int size = int.Parse(Console.ReadLine());
            int[] arr1 = new int[size];
            for (int i = 0; i < arr1.Length; i++)
            {
                Console.Write($"Enter value of arr[{i}] : ");
                arr1[i] = int.Parse(Console.ReadLine());
            }
            int MaxNum = 0;
            int MinNum = 0;
            MinMaxArray(size, arr1, ref MaxNum, ref MinNum);
            Console.WriteLine($"Max Value in the array is : {MaxNum} ");
            Console.WriteLine($"Min Value in the array is : {MinNum} ");
            Console.WriteLine("=========================================");

            #endregion



            #region 7-Create an iterative(non-recursive) function to calculate 
            //the factorial of the number specified as parameter

            Console.Write("Enter your number : ");
            int xx = int.Parse(Console.ReadLine());
            int Result = Factorial(xx);
            Console.WriteLine($"The factorial of {xx} is : {Result}");
            Console.WriteLine("=========================================");

            #endregion


            #region 8-Create a function named "ChangeChar" to modify a letter 
            //in a certain position(0 based) of a string, replacing it with a different letter

            Console.Write("Enter letter : ");
            string letter = Console.ReadLine();
            Console.Write("Enter the position to modify  : ");
            int pos = int.Parse(Console.ReadLine());
            Console.Write("Enter the new character : ");
            char newchar = Console.ReadLine()[0];

            string modified = ChangeChar(letter, pos, newchar);
            Console.WriteLine($"Modified string : {modified}");
            Console.WriteLine("=========================================");

            #endregion


        }
    }
}
