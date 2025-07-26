using System.Linq;
using System.Numerics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Ass04
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region 6- Write a program that allows the user to insert an integer 
            //then print all numbers between 1 to that number.

            Console.Write("Enter Number : ");
            int x = int.Parse(Console.ReadLine());
            for (int i = 1; i <= x; i++)
            {
                Console.WriteLine(i);
            }

            #endregion

            #region 7- Write a program that allows the user to insert an integer then 
            //print a multiplication table up to 12.

            Console.Write("Enter Number : ");
            int y = int.Parse(Console.ReadLine());
            for (int i = 1; i <= 12; i++)
            {
                Console.WriteLine($"{y} x {i} = {y * i}");
            }

            #endregion

            #region 8- Write a program that allows to user to insert number then 
            //print all even numbers between 1 to this number

            Console.Write("Enter Number  : ");
            int e = int.Parse(Console.ReadLine());
            for (int i = 1; i <= e; i++)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine(i);
                }
            }



            #endregion

            #region 9- Write a program that takes two integers then prints the power.

            Console.Write("Enter Number : ");
            int n = int.Parse(Console.ReadLine());
            Console.Write("Enter power : ");
            int p = int.Parse(Console.ReadLine());
            double power = Math.Pow(n, p);
            Console.WriteLine(power);
            #endregion

            #region 10- Write a program to enter marks of five subjects and 
            //calculate total, average and percentage.
            Console.Write("Enter Marks of five subjects (separated by space):  ");
            string[] Numbers = Console.ReadLine().Split(' ');
            double Total = 0;
            for (int i = 0; i < Numbers.Length; i++)
            {
                Total += int.Parse(Numbers[i]);
            }
            double Average = Math.Truncate(Total / Numbers.Length);
            double Precentage = Math.Truncate((Total / 500) * 100);


            Console.WriteLine($"Total Marks {Total}");
            Console.WriteLine($"Average Marks {Average}");
            Console.WriteLine($"Precentage Marks {Precentage}");

            #endregion

            #region 11- Write a program to input the month number and print 
            //the number of days in that month.

            Console.Write("Enter Month Number : ");
            int MonthNumber = int.Parse(Console.ReadLine());

            switch (MonthNumber)
            {
                case 1:
                case 3:
                case 5:
                case 7:
                case 8:
                case 10:
                case 12:
                    Console.WriteLine("The number of days in that month : 31 ");
                    break;
                case 2:
                    Console.WriteLine("The number of days in that month : 28 ");
                    break;
                case 4:
                case 6:
                case 9:
                case 11:
                    Console.WriteLine("The number of days in that month : 30 ");
                    break;
                default:
                    Console.WriteLine("Wrong Month Number ");
                    break;
            }

            #endregion

            #region 12- Write a program to create a Simple Calculator.
            Console.Write("Enter First Number : ");
            double Number1 = int.Parse(Console.ReadLine());

            Console.Write("Enter Operator ( + , - , * , / ) : ");
            char Operator = char.Parse(Console.ReadLine());

            Console.Write("Enter Second Number : ");
            double Number2 = int.Parse(Console.ReadLine());



            switch (Operator)
            {
                case '+':
                    Console.WriteLine($"Result : {Number1 + Number2} ");
                    break;
                case '-':
                    Console.WriteLine($"Result : {Number1 - Number2} ");
                    break;
                case '*':
                    Console.WriteLine($"Result : {Number1 * Number2} ");
                    break;
                case '/':
                    Console.WriteLine($"Result : {Number1 / Number2} ");
                    break;
                default:
                    Console.WriteLine("Invalid Operator");
                    break;
            }

            #endregion

            #region 13- Write a program to allow the user to enter a 
            //string and print the REVERSE of it.

            Console.Write("Enter String : ");
            string S = Console.ReadLine();
            string Reversed = new string(S.Reverse().ToArray());
            Console.WriteLine($"Reversed String : {Reversed}");
            #endregion

            #region 14- Write a program to allow the user to enter int 
            //and print the REVERSED of it.
            Console.Write("Enter Big Number : ");
            int c1 = int.Parse(Console.ReadLine());
            string c2 = Convert.ToString(c1);
            string Rev = new string(c2.Reverse().ToArray());
            Console.WriteLine($"Reverse Number : {Rev}");
            #endregion

            #region 15- Write a program in C# Sharp to find prime 
            //numbers within a range of numbers.
            Console.Write("Input starting number of range: ");
            int w1 = int.Parse(Console.ReadLine());

            Console.Write("Input ending number of range : ");
            int w2 = int.Parse(Console.ReadLine());

            Console.WriteLine($"Prime Numbers between {w1} and {w2} are : ");

            for (int i = w1; i <= w2; i++)
            {
                if (i < 2)
                    continue;
                bool isPrime = true;

                for (int j = 2; j <= Math.Sqrt(i); j++)
                {
                    if (i % j == 0)
                    {
                        isPrime = false;
                        break;
                    }
                }
                if (isPrime)
                {
                    Console.WriteLine(i);
                }
            }


            #endregion

            #region 17- Create a program that asks the user to input three points (x1, y1), 
            //(x2, y2), and (x3, y3), and determines whether these points lie on 
            //a single straight line.
            Console.Write("Enter Point 1 (x1 y1): ");
            string[] I1 = Console.ReadLine().Split();
            int x1 = int.Parse(I1[0]);
            int y1 = int.Parse(I1[1]);

            Console.Write("Enter Point 2 (x2 y2): ");
            string[] I2 = Console.ReadLine().Split();
            int x2 = int.Parse(I2[0]);
            int y2 = int.Parse(I2[1]);

            Console.Write("Enter Point 2 (x3 y3): ");
            string[] I3 = Console.ReadLine().Split();
            int x3 = int.Parse(I3[0]);
            int y3 = int.Parse(I3[1]);



            if ((y2 - y1) * (x3 - x2) == (y3 - y2) * (x2 - x1))
            {
                Console.WriteLine("Points lie On a Staight Line.");
            }
            else
            {
                Console.WriteLine("Points do Not lie On a Staight Line.");
            }
            #endregion

            #region 18- Within a company, the efficiency of workers is evaluated based on 
            //the duration required to complete a specific task. A worker's efficiency level is determined as follows: 
            //- If the worker completes the job within 2 to 3 hours, they are considered highly efficient.
            //- If the worker takes 3 to 4 hours, they are instructed to increase their speed.
            //- If the worker takes 4 to 5 hours, they are provided with training to enhance their speed.
            //- If the worker takes more than 5 hours, they are required to leave the company.
            //To calculate the efficiency of a worker, the time taken for the task is obtained via user input from the keyboard.


            Console.Write("Enter the time taken for the task :  ");
            int Time = int.Parse(Console.ReadLine());  
            switch (Time)
            {
                case int l when l==2 && l < 3:
                    Console.WriteLine("highly efficient");
                    break;
                case int l when l == 3 && l < 4:
                    Console.WriteLine("they are instructed to increase their speed");
                    break;
                case int l when l == 4 && l < 5:
                    Console.WriteLine("they are provided with training to enhance their speed");
                    break;
                case int l when l > 5:
                    Console.WriteLine("they are required to leave the company");
                    break;
                default:
                    Console.WriteLine("Out Of Range");
                    break ;
            }
            #endregion

        }
    }
}
