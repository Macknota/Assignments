namespace Ass05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 19- . Write a program that prints an identity matrix using for loop, 
            //in other words takes a value n from the user and shows the identity table of size n * n.

            Console.Write("Enter The size of identity matrix  : ");
            int X = int.Parse(Console.ReadLine());

            for (int i = 0; i < X; i++)
            {
                for (int j = 0; j < X; j++)
                {
                    if (i == j)
                    {
                        Console.Write(" 1 ");
                    }
                    else
                    {
                        Console.Write(" 0 ");
                    }
                }

                Console.WriteLine();
            }
            #endregion

            #region 20- Write a program in C# Sharp to find the sum of all elements of the array.
            Console.WriteLine("=======================================");
            int Size = 0;
            Console.Write("Enter size of the Array : ");
            Size = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Your Array : ");
            int[] arr = new int[Size];
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write($"Enter arr[{i}]: ");
                arr[i] = int.Parse(Console.ReadLine());
            }
            int B = arr.Sum();
            Console.WriteLine($"Sum Of your array is : {B}");

            #endregion

            #region 21- Write a program in C# Sharp to merge two arrays of the same size sorted in ascending order.

            Console.WriteLine("=======================================");

            int[] ArrMerg = new int[8];

            Console.WriteLine("Enter 4 elements for Arr1 : ");
            int[] Arr2 = new int[4];
            for (int i = 0; i < Arr2.Length; i++)
            {
                Console.Write($"Enter Arr1[{i}]: ");
                Arr2[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("Enter 4 elements for Arr2 : ");
            int[] Arr3 = new int[4];
            for (int i = 0; i < Arr3.Length; i++)
            {
                Console.Write($"Enter Arr2[{i}]: ");
                Arr3[i] = int.Parse(Console.ReadLine());
            }

            int m = 0, l = 0, n = 0;
            while (m < 4 || l < 4)
            {
                ArrMerg[n++] = Arr2[m++];
                ArrMerg[n++] = Arr3[l++];
            }

            Array.Sort(ArrMerg);


            Console.Write($"Merged Sorted Array : ");
            for (int i = 0; i < ArrMerg.Length; i++)
            {
                Console.Write(" ");
                Console.Write(ArrMerg[i]);
            }
            Console.WriteLine();
            #endregion

            #region 22- Write a program in C# Sharp to count the frequency of each element of an array.

            Console.WriteLine("=======================================");

            int[] ArrayFreq = { 1, 2, 4, 4, 2, 4, 1, 5, 7, 7, 8, 8, 5, 5, 5, 5 };
            bool[] Visited = new bool[ArrayFreq.Length];
            for (int i = 0; i < ArrayFreq.Length; i++)
            {
                if (Visited[i] == true)
                    continue;
                int count = 1;

                for (int j = i + 1; j < ArrayFreq.Length; j++)
                {
                    if (ArrayFreq[i] == ArrayFreq[j])
                    {
                        count++;
                        Visited[j] = true;
                    }

                }

                Console.WriteLine($"Freq Of {ArrayFreq[i]}: {count}");
            }

            #endregion

            #region 23- Write a program in C# Sharp to find maximum and minimum element in an array
            Console.WriteLine("=======================================");

            int[] ArrayM = { 10, 2, 44, 4, 2, 4, 1, 7, 8, 9, 0, 100 };
            //int Max =ArrayM.Max();
            //Console.WriteLine($"Max Element : {Max}");
            //int Min = ArrayM.Min();
            //Console.WriteLine($"Min Element : {Min}");

            int Max = ArrayM[0];
            int Min = ArrayM[0];

            for (int i = 1; i < ArrayM.Length; i++)
            {
                if (Max < ArrayM[i])
                {
                    Max = ArrayM[i];
                }


                if (Min > ArrayM[i])
                {
                    Min = ArrayM[i];
                }

            }
            Console.WriteLine($"Max Element : {Max}");
            Console.WriteLine($"Min Element : {Min}");

            #endregion

            #region 24- Write a program in C# Sharp to find the second largest element in an array.

            Console.WriteLine("=======================================");

            int[] ArraySecond = { 10, 2, 44, 4, 2, 4, 1, 7, 8, 9, 0, 43 };
            int MaxFirst = ArraySecond[0];
            int MaxSecond = ArraySecond[0];
            for (int i = 1; i < ArraySecond.Length; i++)
            {
                if (MaxFirst < ArraySecond[i])
                {
                    MaxSecond = MaxFirst;
                    MaxFirst = ArraySecond[i];
                }
                else if (MaxSecond < ArraySecond[i] && ArraySecond[i] != MaxFirst)
                {
                    MaxSecond = ArraySecond[i];
                }

            }
            Console.WriteLine($"Max Element : {MaxFirst}");
            Console.WriteLine($"Second Max Element : {MaxSecond}");


            #endregion

            #region 25-. Consider an Array of Integer values with size N, having values as    
            //in this Example
            Console.WriteLine("=======================================");


            Console.Write("Enter The size of the array  : ");
            int n1 = int.Parse(Console.ReadLine());

            int[] ArrayThird = new int[n];
            Console.WriteLine("Enter the values of the array: ");
            for (int i = 0; i < n1; i++)
            {
                Console.Write($"Arr[{i}] : ");
                ArrayThird[i] = int.Parse(Console.ReadLine());
            }

            int MaxDistance = -1;
            for (int i = 0; i < n1; i++)
            {
                for (int j = i + 1; j < n1; j++)
                {
                    if (ArrayThird[i] == ArrayThird[j])
                    {
                        int distance = j - i - 1;
                        if (distance > MaxDistance)
                        {
                            MaxDistance = distance;
                        }
                    }
                }
            }
            if (MaxDistance != -1)
            {
                Console.WriteLine("The Longest distance between two equal values is : " + MaxDistance);
            }
            else
            {
                Console.WriteLine("No duplicate values found");
            }


            #endregion


            #region 26- Given a list of space separated words, reverse the order of the words.

            Console.WriteLine("=======================================");
            Console.Write("Enter Words separated with Space : ");
            string[] words = Console.ReadLine().Split(" ");
            //Array.Reverse(words);
            Console.Write("Reversed Words : ");

            for (int i = words.Length - 1; i >= 0; i--)
            {
                Console.Write(" ");
                Console.Write(words[i]);
            }
            Console.WriteLine();
            #endregion


            #region 27- Write a program to create two multidimensional arrays of same size. 
            //Accept value from user and store them in first array. 
            //Now copy all the elements of first array on second array and print second array.

            Console.Write("Enter size of the rows  : ");
            int r = int.Parse(Console.ReadLine());
            Console.Write("Enter size of the columns  : ");
            int o = int.Parse(Console.ReadLine());
            int[,] MultiArr1 = new int[r, o];
            int[,] MultiArr2 = new int[r, o];

            Console.WriteLine($"Enter the elements of the array of size {r} * {o} :");
            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < o; j++)
                {
                    Console.Write($"Arr1[{i},{j}] : ");
                    MultiArr1[i, j] = int.Parse(Console.ReadLine());
                }
            }
            Console.WriteLine("First Array : ");
            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < o; j++)
                {
                    Console.Write("  ");
                    Console.Write(MultiArr1[i, j]);
                }
                Console.WriteLine();
            }
            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < o; j++)
                {
                    MultiArr2[i, j] = MultiArr1[i, j];
                }
            }
            Console.WriteLine("Second Array : ");
            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < o; j++)
                {
                    Console.Write("  ");
                    Console.Write(MultiArr2[i, j]);
                }
                Console.WriteLine();
            }


            #endregion



            #region 28- Write a Program to Print One Dimensional Array in Reverse Order
            Console.Write("Enter size of the Array : ");
            int S = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Your Array : ");
            int[] ar = new int[S];
            for (int i = 0; i < ar.Length; i++)
            {
                Console.Write($"Enter arr[{i}]: ");
                ar[i] = int.Parse(Console.ReadLine());
            }
            Console.Write("Reversed Array : ");
            for (int i = ar.Length-1; i >= 0; i--)
            {
                Console.Write(" ");
                Console.Write(ar[i]);
            }

            #endregion

        }


    }
}
