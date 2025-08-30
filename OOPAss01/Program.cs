using System.ComponentModel;
using System.Drawing;
using System.Threading.Channels;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OOPAss01
{
    internal class Program
    {

        #region 1- Create an enum called "WeekDays" with the days of the week(Monday to Sunday) as 
        //its members.Then, write a C# program that prints out all the days of the week
        //using this enum.

        enum WeekDays
        {
            Sunday , 
            Monday , 
            Tuesday ,
            Wednesday ,
            Thursday ,
            Friday ,
            Saturday 
        }

        #endregion


        #region 2- Define a struct "Person" with properties "Name" and "Age". 
        //Create an array of three "Person" objects and populate it with data.Then,
        //write a C# program to display the details of all the persons in the array.

        struct Person()
        {
            public string Name { get; set; }
            public int Age { get; set; }


            public override string ToString()
            {
                return $"Name : {Name} , Age : {Age}";
            }

        }


        #endregion


        #region 3- Create an enum called "Season" with the four seasons
        //(Spring, Summer, Autumn, Winter) as its members.
        //Write a C# program that takes a season name as input from the user
        //and displays the corresponding month range for that season. Note range
        //for seasons ( spring march to may , summer june to august , autumn September to November , winter December to February)

        enum Seasons
        {
            Spring ,
            Summer ,
            Autumn ,
            Winter , 

        }




        #endregion


        #region 4- Assign the following Permissions (Read, write, Delete, Execute) in a form of Enum.
        //	Create Variable from previous Enum to Add and Remove Permission from variable
        //	, check if specific Permission is existed inside variable

        [Flags]
        enum Permissions
        {
            None = 0,
            Read = 1 ,
            Write = 2, 
            Delete = 4 , 
            Execute = 8

        }

        #endregion


        #region 5- Create an enum called "Colors" with the basic colors(Red, Green, Blue)
        //as its members. Write a C# program that takes a color name as input
        //from the user and displays a message indicating whether
        //the input color is a primary color or not.

        [Flags]
        enum Colors
        {
           Red = 0,
           Green = 1 , 
           Blue = 2

        }


        #endregion


        #region 6- Create a struct called "Point" to represent a 2D point with 
        //properties "X" and "Y". Write a C# program that takes two points as
        //input from the user and calculates the distance between them.

        struct Point2D
        {
            public int X { get; set; }
            public int Y { get; set; }
        

            public Point2D(int x, int y)
            {
                X = x; Y = y;
            }

            public double GetDistance(Point2D p1 )
            {
                
                return Math.Sqrt((p1.X - X) * (p1.X - X) + (p1.Y - Y ) * (p1.Y - Y));
               
            }

        
        }


        #endregion


        #region 7- Create a struct called "Person" with properties "Name" and "Age".
        //Write a C# program that takes details of 3 persons as
        //input from the user and displays the name and age of the oldest person.

        struct Person2()
        {
            public string Name { get; set; }
            public int Age { get; set; }


            public override string ToString()
            {
                return $"Name : {Name} , Age : {Age}";
            }

        }

        #endregion



        static void Main(string[] args)
        {

            #region 1- Create an enum called "WeekDays" with the days of the week(Monday to Sunday) as 
            //its members.Then, write a C# program that prints out all the days of the week
            //using this enum.
            foreach (var day in Enum.GetValues(typeof(WeekDays)))
            {
                Console.WriteLine(day);
            }


            #endregion


            #region 2- Define a struct "Person" with properties "Name" and "Age". 
            //Create an array of three "Person" objects and populate it with data.Then,
            //write a C# program to display the details of all the persons in the array.

            Console.WriteLine("------------------------");

            Person[] arr = new Person[3]
            {
                new Person() {Name = "Adel",Age = 24 } , 
                new Person() {Name = "Magdy",Age = 55 } , 
                new Person() {Name = "Macknota",Age = 88 } 

            };
            for (int i = 0; i < arr.Length; i++) 
                {
                Console.WriteLine(arr[i]);
                }

            #endregion


            #region 3- Create an enum called "Season" with the four seasons
            //(Spring, Summer, Autumn, Winter) as its members.
            //Write a C# program that takes a season name as input from the user
            //and displays the corresponding month range for that season. Note range
            //for seasons ( spring march to may , summer june to august , autumn September to November , winter December to February)

            Console.WriteLine("------------------------");


            Seasons season = new Seasons();

               
            while (true) 
            {
                Console.Write("Enter Season Name (Spring, Summer, Autumn, Winter) : ");

                string input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input) && input.All(Char.IsLetter)

                && Enum.TryParse(input, true, out season))
                {
                    break;
                }

            }
                
            switch (season)
            {
                    case Seasons.Spring:
                        Console.WriteLine("March to May");
                        break;
                    case Seasons.Summer:
                        Console.WriteLine("June to August");
                        break;
                    case Seasons.Autumn:
                        Console.WriteLine("September to November");
                        break;
                    case Seasons.Winter:
                        Console.WriteLine("December to February");
                        break;
            }



            #endregion


            #region 4- Assign the following Permissions (Read, write, Delete, Execute) in a form of Enum.
            //	Create Variable from previous Enum to Add and Remove Permission from variable
            //	, check if specific Permission is existed inside variable

            Console.WriteLine(value: "------------------------");

            Permissions test1 = Permissions.Read | Permissions.Write ;
            Console.WriteLine("Initial variable : " + test1);


            test1 |= Permissions.Delete;
            Console.WriteLine("After Add Delete : " + test1);

            test1 &= ~(Permissions.Write);
            Console.WriteLine("After Remove Write : " + test1);



            if(test1.HasFlag(Permissions.Read))
            {
                Console.WriteLine("User has read permission");
            }
            else
            {
                Console.WriteLine("User doesn't have Read permission.");
            }


            #endregion



            #region 5- Create an enum called "Colors" with the basic colors(Red, Green, Blue)
            //as its members.Write a C# program that takes a color name as input
            //from the user and displays a message indicating whether
            //the input color is a primary color or not.


            while (true)
            {
                Console.WriteLine(value: "------------------------");
                Console.Write(value: "Enter Color: ");

                string color = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(color) && color.All(Char.IsLetter) && color.Length >= 3)
                {
                    if (Enum.TryParse(typeof(Colors), color, true, out object c))
                    {
                        Console.WriteLine("The input color is a primary color");
                    }
                    else
                    {
                        Console.WriteLine("The input color is Not a primary color");
                    }
                    break;
                }
                

            }

            #endregion


            #region 6- Create a struct called "Point" to represent a 2D point with 
            //properties "X" and "Y". Write a C# program that takes two points as
            //input from the user and calculates the distance between them.

            Console.WriteLine(value: "------------------------");

            Point2D p1 = new Point2D() { X = 0, Y = 0 };
            Point2D p2 = new Point2D() { X = 3, Y = 4 };
            Console.WriteLine($"The distance between ({p1.X},{p1.Y}) and ({p2.X},{p2.Y}) = {p1.GetDistance(p2)}");

            #endregion



            #region 7- Create a struct called "Person" with properties "Name" and "Age".
            //Write a C# program that takes details of 3 persons as
            //input from the user and displays the name and age of the oldest person.


            Console.WriteLine(value: "------------------------");

            Person2[] persons = new Person2[3];

            for (int i = 0; i < persons.Length; i++)
            {
                while (true)
                {
                    Console.Write($"Enter Name for person {i + 1} : ");
                    string inputName = Console.ReadLine();

                    if (!string.IsNullOrWhiteSpace(inputName) && inputName.All(Char.IsLetter))
                    {
                        persons[i].Name = inputName;
                        break;
                    }
                    Console.WriteLine("Invalid name! Please enter letters only.");
                }

                while (true)
                {
                    Console.Write($"Enter Age for person {i + 1} : ");
                    string inputAge = Console.ReadLine();

                    if (int.TryParse(inputAge, out int age) && age > 0)
                    {
                        persons[i].Age = age;
                        break;
                    }
                    Console.WriteLine("Invalid age! Please enter a positive number only.");
                }

            }

            Person2 oldest = new Person2();
            for (int i = 0; i < persons.Length; i++)
            {
                if (persons[i].Age > oldest.Age)
                {
                    oldest = persons[i];
                }
            }
            Console.WriteLine($"The name of the oldest person is" +
                $" {oldest.Name} and his age is {oldest.Age} ");

            #endregion











            #region Part 02 :Encapsulation

            Console.WriteLine(value: "------------------------");

            Employees[] EmpArr = new Employees[3];


            EmpArr[0] = new Employees(1, "Adel", Security_privileges.DBA, 4000,new Hiring_Date(1 , 1 , 2025)  , 'm');
            EmpArr[1] = new Employees(2, "Magdy", Security_privileges.Guest, 5000,new Hiring_Date(1 , 4 , 2024)  , 'm');
            EmpArr[2] = new Employees(3, "Macknora", Security_privileges.Secretary, 6000,new Hiring_Date(1 , 4 , 2022)  , 'f');

            #endregion
            Console.WriteLine(EmpArr[0]);
            Console.WriteLine(EmpArr[1]);
            Console.WriteLine(EmpArr[2]);

            Console.WriteLine(value: "------------------------");

        }
    }
}
