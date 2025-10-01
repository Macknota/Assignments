using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssAd02
{
    internal class FixedSizeList<T>
    {
        public int Capacity { get; set; }
        public T[] Items { get; set; }
        public int Count { get; set; }
        public FixedSizeList(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentException("Capacity must be greater than zero.");
            Capacity = capacity;
            Items = new T[capacity];
            Count = 0;
        }

        public void Add(T item)
        {
            if (Count <= Capacity)
            {
                Items[Count] = item;
                Count++;
            }
            else
            {
                throw new InvalidOperationException("The list is full, you can't add more elements.");
            }
        }

        public T GetElement( int index )
        {
            if (index <= Count || index >= 0)
            {
                return(Items[index]); 
            }
            else
                throw new IndexOutOfRangeException("Invalid index.");


        }
        public void PrintAll()
        {
            for (int i = 0; i < Count; i++)
            {
                Console.Write(Items[i] + " ");
            }
            Console.WriteLine();
        }


    }
}
