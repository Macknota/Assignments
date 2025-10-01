using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics.X86;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading;
using static AssLINQ01.ListGenerator;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace AssLINQ01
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


            #region LINQ - Ordering Operators
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");
            Console.WriteLine();
            Console.WriteLine("LINQ - Ordering Operators");
            Console.WriteLine();

            //1.Sort a list of products by name
            var Res = ProductList.OrderBy(x => x.ProductName);
            foreach (var item in Res)
            { Console.WriteLine(item); }



            //2.Uses a custom comparer to do a case -insensitive sort of the words in an array.
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");

            string[] Arrr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            var Res2 = Arrr.OrderBy(x => x, StringComparer.OrdinalIgnoreCase);
            foreach (var item in Res2)
            { Console.WriteLine(item); }



            //3.Sort a list of products by units in stock from highest to lowest.
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");
            var Res3 = ProductList.OrderByDescending(x => x.UnitsInStock);

            foreach (var item in Res3)
            { Console.WriteLine(item); }




            //4.Sort a list of digits, first by length of their name, and then alphabetically by the name itself.

            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");


            string[] Arrr2 = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            var Res4 = Arrr2.OrderBy(x => x.Length)
                .ThenBy(X => X);

            foreach (var item in Res4)
            { Console.WriteLine(item); }



            //5.Sort first by-word length and then by a case -insensitive sort of the words in an array.

            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");

            string[] Arrr3 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var Res5 = Arrr3.OrderBy(x => x.Length)
                .ThenBy(x => x, StringComparer.OrdinalIgnoreCase);

            foreach (var item in Res5)
            { Console.WriteLine(item); }




            //6.Sort a list of products, first by category, and then by unit price, from highest to lowest.
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");

            var Res6 = ProductList.OrderByDescending(x => x.Category)
                           .ThenByDescending(x => x.UnitPrice);

            foreach (var item in Res6)
            { Console.WriteLine(item); }





            //7.Sort first by-word length and then by a case -insensitive descending sort of the words in an array.


            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");

            string[] Arrr4 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var Res7 = Arrr4.OrderByDescending(x => x.Length)
                .ThenByDescending(x => x, StringComparer.OrdinalIgnoreCase);

            foreach (var item in Res7)
            { Console.WriteLine(item); }


            //8.Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array.
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");


            string[] Arrr5 = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            var Res8 = Arrr5.Where(X => X.Length > 1 && X[1] == 'i')
                            .Reverse()
                            .ToList();

            foreach (var item in Res8)
            { Console.WriteLine(item); }

            #endregion


            #region LINQ - Transformation Operators
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");
            Console.WriteLine();
            Console.WriteLine("LINQ - Transformation Operators");
            Console.WriteLine();

            //1.Return a sequence of just the names of a list of products.


            var rres = ProductList.Select(X => X.ProductName);

            foreach (var item in rres)
            { Console.WriteLine(item); }



            //2.Produce a sequence of the uppercase and lowercase versions of each word in the original array(Anonymous Types).
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");

            string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };

            var rres2 = from W in words
                        select new
                        {
                            Uppercase = W.ToUpper(),
                            Lowercase = W.ToLower(),
                        };

            foreach (var item in rres2)
            { Console.WriteLine(item); }





            //3.Produce a sequence containing some properties of Products, including UnitPrice which is renamed to Price in the resulting type.
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");

            var rres3 = ProductList.Select(X => new { X.ProductName, X.ProductID, Price = X.UnitPrice });

            rres3 = from P in ProductList
                    select new
                    {
                        P.ProductName,
                        P.ProductID,
                        Price = P.UnitPrice
                    };



            foreach (var item in rres3)
            { Console.WriteLine(item); }





            //4.Determine if the value of int in an array matches their position in the array.
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");
            int[] Arrr6 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            var rres4 = Arrr6.Select((P, index) => $"{P}: {P == index}");
            

            Console.WriteLine("Number: In-Place? ");


            foreach (var item in rres4)
            { 
                Console.WriteLine($"{item}"); 
            }




            //5.Returns all pairs of numbers from both arrays such that the number from numbersA is less than the number from numbersB.
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");

            int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            int[] numbersB = { 1, 3, 5, 7, 8 };

            var rres5 = from A in numbersA
                        from B in numbersB
                        where A < B
                        select ( $"{A} is less than { B } ");

            Console.WriteLine("Pairs where a < b: ");
            foreach (var item in rres5)
            { Console.WriteLine(item); }




            //6.Select all orders where the order total is less than 500.00.
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");

            var rres6 = from P in CustomerList
                        from C in P.Orders
                        where C.Total < (decimal)500.00
                        select C;


            foreach (var item in rres6)
            { Console.WriteLine(item); }



            //7.Select all orders where the order was made in 1998 or later.
            Console.WriteLine(value: "-----------------------------------------------------------------------------------------------------------------");

            var rres7 = from P in CustomerList
                        from C in P.Orders
                        where C.OrderDate.Year >= 1998
                        select C;


            foreach (var item in rres7)
            { Console.WriteLine(item); }

            Console.WriteLine();
            #endregion

        }
    }
}
