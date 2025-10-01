using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssAD01
{
    internal class BubbleSort : IComparable<BubbleSort>
    {
        public static void Swap<T>(ref T X, ref T Y)
        {
            T temp = X;
            X = Y;
            Y = temp;
        }
      
 

        public static void Sort<T>(T[] Arr) where T : IComparable
        {
            if (Arr?.Length > 0)
            {
                for (int i = 0; i < Arr.Length; i++)
                {
                    bool swapped = false;
                    for (int j = 0; j < Arr.Length-1-i; j++)
                    {
                        if (Arr[j].CompareTo(Arr[j + 1]) > 0)
                            Swap(ref Arr[j], ref Arr[j + 1]);
                            swapped = true;
                    }
                    if (!swapped)
                        break;
                     
                }
               

            }
        }

        public int CompareTo(BubbleSort? other)
        {
            if(other is not null)
            {
                return other.CompareTo(this);
            }
            return 1;
        }

        public static void PrintArray<T>(T[] arr)
        {
            foreach (T item in arr)
            {
                Console.Write($"{item} ");
            }
            Console.WriteLine();
        }
    }
}
