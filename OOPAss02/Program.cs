using System.Drawing;
using System.Reflection;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OOPAss02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region First Project
            //2.Override the ToString Function to produce this output:
            //Point3D P = new Point3D(10, 10, 10);
            //Console.WriteLine(P.ToString());
            // Output: “Point Coordinates: (10, 10, 10)”.

            Point3D p = new Point3D(10 , 10 , 10);

            Console.WriteLine(p.ToString());

            //3.Read from the User the Coordinates for 2 points P1,
            //    P2(Check the input using try Pares, Parse, Convert).
            int p1 = 0, p2 = 0;
            bool flag;

            while (true)
            {
                Console.Write("Enter Coordinates for P1.X : ");
                string r1 = Console.ReadLine();

                Console.Write("Enter Coordinates for P1.y : ");
                string r2 = Console.ReadLine();

                flag = (int.TryParse(r1, out p1) && int.TryParse(r2, out p2));
                if (flag == true)
                { break; }
                else
                {
                    Console.WriteLine("Please Enter Only numbers. ");
                }

            }

            int p3 = 0, p4 = 0;

            while (true)
            {
                Console.Write("Enter Coordinates for P2.X : ");
                string r3 = Console.ReadLine();

                Console.Write("Enter Coordinates for P2.y : ");
                string r4 = Console.ReadLine();

                flag = (int.TryParse(r3, out p3) && int.TryParse(r4, out p4));
                if (flag == true)
                { break; }
                else
                {
                    Console.WriteLine("Please Enter Only numbers. ");
                }

            }

            Point3D Point1 = new Point3D(p1, p2);
            Console.WriteLine($"Your First Point  : ({p1},{p2})");
            Point3D Point2 = new Point3D(p3, p4);
            Console.WriteLine($"Your Second Point  : ({p3},{p4})");



            //4.Try to use ==
            //If(P1 == P2)   Does it work properly? 
            //---> It doesnot work because it's need to assign a new operator overloading .

            if (Point1 == Point2)
            {
                Console.WriteLine("They are equals.");
            }
            else
            {
                Console.WriteLine("They are not equals.");
            }
            Console.WriteLine("--------------------------------------");


            //5.Define an array of points and sort this array based on X & Y coordinates.

            Point3D[] ArrPoint = new Point3D[4];

            ArrPoint[0] = new Point3D(3,6 , 9);
            ArrPoint[1] = new Point3D(3,2  , 7);
            ArrPoint[2] = new Point3D(1,4 , 8);
            ArrPoint[3] = new Point3D(6,8 ,6);
            Console.WriteLine("The arrays after sorting : ");

            Array.Sort(ArrPoint);
            foreach(var arr in ArrPoint )
            {
                Console.WriteLine(arr);
            }


            Console.WriteLine("--------------------------------------");

            //Clone 
            Point3D original = new Point3D(10,10,10);
            Point3D copy = (Point3D)original.Clone();

            Console.WriteLine("Original : " + original);
            Console.WriteLine("Copy : " + copy);


            #endregion


            #region Second Project:


            Console.WriteLine("--------------------------------------");
            //Define Class Maths that has four methods: Add, Subtract, Multiply
            //    , and Divide, each of them takes two parameters.Call each method in Main().

            /*
             *------Before Modifying--------
            double value;
            Maths maths = new Maths();
            value = maths.Add(4, 5);
            Console.WriteLine($"{maths.X} + {maths.Y} = {value}" );

            value = maths.Subtrat(4 , 5);
            Console.WriteLine($"{maths.X} - {maths.Y} = {value}");

            value = maths.Multiply(4 , 5);
            Console.WriteLine($"{maths.X} * {maths.Y} = {value}");

            value = maths.Divide(4 , 5);
            Console.WriteLine($"{maths.X} / {maths.Y} = {value}");
            */

            //Modify the program so that you do not have to 
            //    create an instance of class to call the four methods.
            
            
            //*------After Modifying--------


            double value;
            value = Maths.Add(4, 5);
            Console.WriteLine($"{Maths.X} + {Maths.Y} = {value}");

            value = Maths.Subtract(4, 5);
            Console.WriteLine($"{Maths.X} - {Maths.Y} = {value}");

            value = Maths.Multiply(4, 5);
            Console.WriteLine($"{Maths.X} * {Maths.Y} = {value}");

            value = Maths.Divide(4, 5);
            Console.WriteLine($"{Maths.X} / {Maths.Y} = {value}");

            Console.WriteLine("--------------------------------------");



            #endregion



            #region Third Project:

            Duration D1 = new Duration(1,10,15);
            Console.WriteLine(D1.ToString());


            Duration D2 = new Duration(3600);
            Console.WriteLine(D2.ToString());


            Duration D3 = new Duration(7800);
            //Console.WriteLine(D3.ToString());

            Duration D4 = new Duration(666);
            //Console.WriteLine(D4.ToString());

            if (D2 > D3)
                Console.WriteLine("D3 < D2");
            else
                Console.WriteLine("D3 > D2");


            //D1 = D1 - D2;
            //Console.WriteLine(D1.ToString());

            Duration d5 = D2 + D3;
            Duration d6 = D3 - D4;
            Duration d7 = 334 + D4;
            Duration d8 = D4 + 100;

            Duration d9 = new Duration(3000);
            Duration d10 = new Duration(3000);
            Console.WriteLine($" {d9} + {d10}");


            Console.WriteLine($" {--d9} + {++d10}");
            
            if (D1)
                Console.WriteLine("true");
            else 
                Console.WriteLine("false");




            DateTime dt=DateTime.Now;
            Console.WriteLine(dt);
            DateTime dt1=(DateTime)(d9);
            Console.WriteLine(dt1);

            #endregion

        }
    }
}
