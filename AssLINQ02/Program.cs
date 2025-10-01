using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlTypes;
using System.Runtime.Intrinsics.X86;
using System.Text.RegularExpressions;
using System.Threading;
using static AssLINQ02.ListGenerator;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace AssLINQ02
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region LINQ - Element Operators

            Console.WriteLine("LINQ - Element Operators");
            Console.WriteLine();
            //1.Get first Product out of Stock
            var Result = ProductList.FirstOrDefault(P => P.UnitsInStock == 0);
            Console.WriteLine(Result);


            //2.Return the first product whose Price > 1000, unless there is no match, in which case null is returned.
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");
            var Result2 = ProductList.FirstOrDefault(P => P.UnitPrice > 1000);
            Console.WriteLine(Result2);


            //3.Retrieve the second number greater than 5
            Console.WriteLine("-----------------------------------------------------------------------------------------------------------------");

            int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var Result3 = Arr.Where(P => P > 5)
                             .OrderBy(P => P)
                             .Skip(1)
                             .FirstOrDefault();
            Console.WriteLine(Result3);

            #endregion


            #region LINQ - Aggregate Operators
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");
            Console.WriteLine();
            Console.WriteLine("LINQ - Aggregate Operators");
            Console.WriteLine();


            //1.Uses Count to get the number of odd numbers in the array

            int[] Arr2 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var result01 = Arr2.Count(P => P % 2 != 0);


            Console.WriteLine($"The Number Of odd numbers is : {result01}");
            Console.WriteLine();



            //2.Return a list of customers and how many orders each has.
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");

            var result02 = from C in CustomerList
                           select new { CustomerName = C.CustomerName, NumberOfOrders = C.Orders.Count() };

            foreach (var item in result02)
            { Console.WriteLine($"{item} "); }
            Console.WriteLine();



            //3.Return a list of categories and how many products each has
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");

            var result03 = from P in ProductList
                           group P by P.Category
                           into g
                           select new
                           {
                               Category = g.Key,
                               NumberOfProducts = g.Count()
                           };

            foreach (var item in result03)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine();


            //4.Get the total of the numbers in an array.
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");

            int[] Arr3 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            var result04 = Arr3.Sum(P => P);
            Console.WriteLine($"The total of the numbers in an array: {result04}");



            //5.Get the total number of characters of all words in dictionary_english.txt(Read dictionary_english.txt into Array of String First).
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");

            string[] dictionary_english = File.ReadAllLines("dictionary_english.txt");

            var result05 = dictionary_english.Sum(P => P.Length);

            Console.WriteLine($"The total number of characters of all words in dictionary_english.txt: {result05}");


            //6.Get the length of the shortest word in dictionary_english.txt(Read dictionary_english.txt into Array of String First).
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");

            var result06 = dictionary_english.Min(P => P.Length);

            Console.WriteLine($"The length of the shortest word in dictionary_english.txt: {result06}");



            //7.Get the length of the longest word in dictionary_english.txt(Read dictionary_english.txt into Array of String First).
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");

            var result07 = dictionary_english.Max(P => P.Length);

            Console.WriteLine($"The length of the longest word in dictionary_english.txt: {result07}");


            //8.Get the average length of the words in dictionary_english.txt(Read dictionary_english.txt into Array of String First).
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");

            var result08 = dictionary_english.Average(P => P.Length);

            Console.WriteLine($"The average length of the words in dictionary_english.txt: {result08}");


            //9.Get the total units in stock for each product category.
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");

            var result09 = from P in ProductList
                           group P by P.Category
                           into g
                           select new
                           {
                               Category = g.Key,
                               unitsInStock = g.Sum(P => P.UnitsInStock)
                           };
            foreach (var item in result09)
            {
                Console.WriteLine(item);
            }



            //10.Get the cheapest price among each category's products
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");

            var result10 = from P in ProductList
                           group P by P.Category
                           into g
                           select new
                           {
                               Category = g.Key,
                               CheapestPrice = g.Min(P => P.UnitPrice)
                           };
            foreach (var item in result10)
            {
                Console.WriteLine(item);
            }


            //11.Get the products with the cheapest price in each category(Use Let)
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");

            var result11 = from P in ProductList
                           group P by P.Category
                           into g
                           let MinPrice = g.MinBy(P => P.UnitPrice)
                           select new
                           {
                               Category = g.Key,
                               productWithcheapestPrice = MinPrice
                           };

            foreach (var item in result11)
            {
                Console.WriteLine(item);
            }

            //12.Get the most expensive price among each category's products.
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");

            var result12 = from P in ProductList
                           group P by P.Category
                           into g
                           select new
                           {
                               Category = g.Key,
                               MostExpensivePrice = g.Max(P => P.UnitPrice)
                           };
            foreach (var item in result12)
            {
                Console.WriteLine(item);
            }


            //13.Get the products with the most expensive price in each category.
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");

            var result13 = from P in ProductList
                           group P by P.Category
                           into g
                           select new
                           {
                               Category = g.Key,
                               productWithMostExpensivePrice = g.MaxBy(P => P.UnitPrice)
                           };

            foreach (var item in result13)
            {
                Console.WriteLine(item);
            }


            //14.Get the average price of each category's products.
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");

            var result14 = from P in ProductList
                           group P by P.Category
                           into g
                           select new
                           {
                               Category = g.Key,
                               AveragePrice = g.Average(P => P.UnitPrice)
                           };

            foreach (var item in result14)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine();

            #endregion


            #region LINQ - Set Operators
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");
            Console.WriteLine();
            Console.WriteLine("LINQ - Set Operators");
            Console.WriteLine();

            //1.Find the unique Category names from Product List
            var res44 = (from P in ProductList
                        select P.Category).Distinct();

            foreach(var item in res44)
                { Console.WriteLine(item); }



            //2.Produce a Sequence containing the unique first letter from both product and customer names.
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");

            var res55 = (from P in ProductList
                         select P.ProductName[0]
                        )
                        .Union
                        (from C in CustomerList
                         select C.CustomerName[0]
                        );
                        
                        

            foreach (var item in res55)
            { Console.WriteLine(item); }


            //3.Create one sequence that contains the common first letter from both product and customer names.
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");
            var res56 = (from P in ProductList
                         select P.ProductName[0]
                        )
                        .Intersect
                        (from C in CustomerList
                         select C.CustomerName[0]
                        );
                        


            foreach (var item in res56)
            { Console.WriteLine(item); }


            //4.Create one sequence that contains the first letters of product names that are not also first letters of customer names.
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");
            var res57 = (from P in ProductList
                         select P.ProductName[0]
                        )
                        .Except
                        (from C in CustomerList
                         select C.CustomerName[0]
                        );



            foreach (var item in res57)
            { Console.WriteLine(item); }




            //5.Create one sequence that contains the last Three Characters in each name of all customers and products, including any duplicates
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");
            
            var res58 = (from P in ProductList
                         select P.ProductName.Length >= 3 ?
                         P.ProductName.Substring(P.ProductName.Length - 3) : 
                         P.ProductName
                        )
                        .Concat
                        (from C in CustomerList
                         select C.CustomerName.Length >= 3 ?
                         C.CustomerName.Substring(C.CustomerName.Length - 3) :
                         C.CustomerName
                        );



            foreach (var item in res58)
            { Console.WriteLine(item); }




            #endregion


            #region LINQ - Quantifiers
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");
            Console.WriteLine();
            Console.WriteLine("LINQ - Quantifiers");
            Console.WriteLine();

            //1.Determine if any of the words in dictionary_english.txt(Read dictionary_english.txt into Array of String First) contain the substring 'ei'.
            string[] Words = File.ReadAllLines("dictionary_english.txt");

            var Exist = Words.Any(P => P.Contains( "ei"));
            Console.WriteLine(Exist);




            //2.Return a grouped a list of products only for categories that have at least one product that is out of stock.
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");

            var rrr = from P in ProductList
                      group P by P.Category into g
                      where g.Any(P => P.UnitsInStock == 0)
                      select g;

                     
            foreach(var item in rrr)
            { 
                Console.WriteLine(item.Key); 
                foreach(var item2 in item)
                {  Console.WriteLine($"....{ item2}"); }
            }


            //3.Return a grouped a list of products only for categories that have all of their products in stock.
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");
            var rrr2 = from P in ProductList
                      group P by P.Category into g
                      where g.All(P => P.UnitsInStock > 0)
                      select g;


            foreach (var item in rrr2)
            {
                Console.WriteLine(item.Key);
                foreach (var item2 in item)
                { Console.WriteLine($"....{item2}"); }
            }




            #endregion


            #region LINQ – Grouping Operators
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");
            Console.WriteLine();
            Console.WriteLine("LINQ – Grouping Operators");
            Console.WriteLine();

            //1.Use group by to partition a list of numbers by their remainder when divided by 5
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");


            List<int> numbers = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };

            var reess = from P in numbers
                        group P by P % 5 into g
                        select g;


            foreach (var item in reess)
            {
                Console.WriteLine($"Numbers with a reminder of {item.Key} when divided by 5:");
                foreach (var item2 in item)
                { Console.WriteLine($"{item2}"); }
            }


            //2.Uses group by to partition a list of words by their first letter.
            // Use dictionary_english.txt for Input
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");

            string[] Words2 = File.ReadAllLines("dictionary_english.txt");

            var reess2 = from P in Words2
                         group P by P[0] into g
                         select g;

            //foreach (var item in reess2)
            //{
            //    Console.WriteLine($".................{item.Key}");
            //    foreach (var item2 in item)
            //    { Console.WriteLine($"-{item2}"); }
            //}




            //3.Consider this Array as an Input
            //Use Group By with a custom comparer that matches words that are consists of the same Characters Together
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");

            string[] Arr44 = { "from", "salt", "earn", "last", "near", "form" };

            var reess3 = Arr44.GroupBy(W => W, new NameComparer());

            foreach (var item in reess3)
            {
                Console.WriteLine($"Group: {item.Key}");
                foreach (var item2 in item)
                { Console.WriteLine($"{item2}"); }
            }

            Console.WriteLine();
            #endregion

        }
    }
}
