using System.Collections;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AssAd02
{
    internal class Program
    {

        public static void PrintArrayList(ArrayList list)
        {
            foreach (var item in list)
            {
                Console.Write($"{item} ");
            }
            Console.WriteLine();
        }
        public static void PrintList<T>(List<T> list)
        {
            foreach (var item in list)
            {
                Console.Write($"{item} ");
            }
            Console.WriteLine();
        }


        #region Q1:
        public static void ReverseArrayList(ArrayList list)
        {
            for (int i = 0; i < list.Count / 2; i++)
            {
                int index = list.Count - 1 - i;
                object temp = list[index];
                list[index] = list[i];
                list[i] = temp;
            }
        }
        public static void ReverseArrayList2(ArrayList list)
        {
            int left = 0;
            int right = list.Count - 1;
            while (left < right)
            {
                object temp = list[left];
                list[left] = list[right];
                list[right] = temp;
                left++;
                right--;
            }
        }
        #endregion

        #region Q2:
        public static ArrayList GetEven(ArrayList list)
        {
            ArrayList EvenArray = new ArrayList();
            for (int i = 0; i < list.Count; i++)
            {
                if ((int)list[i] % 2 == 0)
                {
                    EvenArray.Add(list[i]);
                }
            }
            return EvenArray;
        }

        #endregion


        #region Q6:
        public static int[] RemoveDuplicate(int[] arr)
        {
            List<int> newlist = new List<int>();

            for (int i = 0; i < arr.Length; i++)
            {
                if (!newlist.Contains(arr[i]))
                {
                    newlist.Add(arr[i]);
                }
            }
            return newlist.ToArray();
        }

        #endregion

        #region Q7:
        public static int[] RemoveOdd(int[] arr)
        {
            List<int> newlist = new List<int>();

            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] %2 == 0)
                {
                    newlist.Add(arr[i]);
                }
            }
            return newlist.ToArray();
        }

        #endregion

        static void Main(string[] args)
        {
            #region Q1:
            Console.WriteLine("Q1:");
            //1.You are given an ArrayList containing a sequence of elements.
            //try to reverse the order of elements in the ArrayList
            //in-place(in the same arrayList) without using the built-in
            //Reverse.Implement a function that takes the ArrayList as input
            //and modifies it to have the reversed order of elements.

            ArrayList arrayList = new ArrayList() { 1, 2, 3, 4, 5, 6, 7 };

            Console.Write("Before Reversing: ");
            PrintArrayList(arrayList);

            Console.WriteLine();

            Console.Write("After Reversing: ");
            ReverseArrayList2(arrayList);
            PrintArrayList(arrayList);
            #endregion

            #region Q2:

            //2.	You are given a list of integers. Your task is to find
            //and return a new list containing only the even numbers from the given list.

            Console.WriteLine(value: "====================================================");
            Console.WriteLine("Q2:");

            ArrayList arrayList2 = new ArrayList() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            Console.Write("The list: ");
            PrintArrayList(arrayList2);

            Console.Write("The Even Numbers: ");
            ArrayList EvenList = GetEven(arrayList2);
            PrintArrayList(EvenList);
            Console.WriteLine("====================================================");

            #endregion

            #region Q3:
            Console.WriteLine("Q3:");

            //3.	implement a custom list called FixedSizeList<T> with a predetermined capacity.
            //This list should not allow more elements than its capacity and
            //should provide clear messages if one tries to exceed it or access invalid indices.

            //Requirements:
            //1.Create a generic class named FixedSizeList<T>.
            //2.Implement a constructor that takes the fixed capacity of the list as a parameter.
            //3.Implement an Add method that adds an element to the list, but throws an exception if the list is already full.
            //4.Implement a Get method that retrieves an element at a specific index in the list but throws an exception for invalid indices.


            FixedSizeList<int> fixedlist = new FixedSizeList<int>(5);

            fixedlist.Add(1);
            fixedlist.Add(2);
            fixedlist.Add(3);
            fixedlist.Add(item: 4);


            Console.Write("The list with capacity 5 Before Adding an element : ");
            fixedlist.PrintAll();


            fixedlist.Add(item: 5);
            Console.Write("The list with capacity 5 After Adding an element : ");
            fixedlist.PrintAll();


            //Console.WriteLine("The list with capacity 5 trying to add an element out of it's capacity: ");
            //fixedlist.Add( 5);

            Console.WriteLine();
            int i = 2;
            Console.WriteLine($"The element at index {i} is : {fixedlist.GetElement(i)} ");
            Console.WriteLine(value: "====================================================");


            #endregion

            #region Q4:
            Console.WriteLine("Q4:");

            //4.Given an array  consists of  numbers with size N and number of queries,
            //in each query you will be given an integer X, and you should print
            //how many numbers in array that is greater than  X.

            int n, q;
            while (true)
            {
                Console.Write("Enter size of the array: ");
                if (int.TryParse(Console.ReadLine(), out n) && n > 0)
                {
                    break;
                }
            }
            int[] arr = new int[n];

            while (true)
            {
                Console.Write("Enter number of the queries: ");
                if (int.TryParse(Console.ReadLine(), out q) && q > 0)
                {
                    break;
                }
            }

            int[] queries = new int[q];



            for (int t = 0; t < arr.Length; t++)
            {
                int y = 0;
                while (true)
                {
                    Console.Write(value: $"Enter values arr[{t}] : ");
                    if (int.TryParse(Console.ReadLine(), out y))
                    {
                        break;
                    }
                }
                arr[t] = y;
            }


            for (int t2 = 0; t2 < queries.Length; t2++)
            {

                int y = 0;
                while (true)
                {
                    Console.Write(value: $"Enter values query {t2 + 1}: ");
                    if (int.TryParse(Console.ReadLine(), out y))
                    {
                        break;
                    }
                }
                queries[t2] = y;
            }


            foreach (int item in queries)
            {
                int count = 0;
                for (int u = 0; u < arr.Length; u++)
                {
                    if (arr[u] > item)
                        count++;
                }
                Console.WriteLine(count);
            }



            #endregion

            #region Q5:
            Console.WriteLine(value: "====================================================");
            Console.WriteLine("Q5:");
            //5.	Given a number N and an array of N numbers. Determine
            //if it's palindrome or not.


            int f = 0;
            while (true)
            {
                Console.Write("Enter size of the array: ");
                if (int.TryParse(Console.ReadLine(), out f) && f > 0)
                {
                    break;
                }
            }
            int[] palinarr = new int[f];


            for (int l = 0; l < palinarr.Length; l++)
            {
                int y = 0;
                while (true)
                {
                    Console.Write(value: $"Enter values arr[{l}] : ");
                    if (int.TryParse(Console.ReadLine(), out y))
                    {
                        break;
                    }
                }
                palinarr[l] = y;
            }


            bool flag = true;

            int right = palinarr.Length - 1;
            int left = 0;
            while (right > left)
            {
                if (palinarr[right] != palinarr[left])
                {
                    flag = false;
                    break;
                }

                left++;
                right--;
            }


            if (flag)
            {
                Console.WriteLine("yes");
            }
            else
            {
                Console.WriteLine("no");

            }


            #endregion


            #region Q6:
            //6.Given an array, implement a function to remove duplicate elements from an array.
            Console.WriteLine(value: "====================================================");
            Console.WriteLine("Q6:");

            int[] DupArr = { 1, 1, 2, 2, 3, 4, 4, 5, 6, 7, 7, 8, 8, 9, 10 };
            Console.WriteLine();
            Console.WriteLine("Before remove duplicate elements : ");
            foreach (int item in DupArr)
            {
                Console.Write($"{item} " );
            }


            int[] Removed =RemoveDuplicate(DupArr);
            Console.WriteLine();
            Console.WriteLine("After remove duplicate elements : ");
            foreach (int item in Removed)
            {
                Console.Write($"{item} " );
            }
            Console.WriteLine();
            Console.WriteLine(value: "====================================================");

            #endregion


            #region Q7:

            //7. Given an array list , implement a function to remove all odd numbers from it.
            Console.WriteLine(value: "====================================================");
            Console.WriteLine("Q7:");

            int[] oddArr = { 1, 2, 3, 4, 6, 7, 8, 9, 10 };
            Console.WriteLine();
            Console.WriteLine("Before remove Odd elements : ");
            foreach (int item in oddArr)
            {
                Console.Write($"{item} ");
            }


            int[] removeOdd = RemoveOdd(oddArr);
            Console.WriteLine();
            Console.WriteLine("After remove Odd elements : ");
            foreach (int item in removeOdd)
            {
                Console.Write($"{item} ");
            }
            Console.WriteLine();
            Console.WriteLine(value: "====================================================");


            #endregion

        }
    }
}
