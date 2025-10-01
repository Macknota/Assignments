using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssAd04
{

    // --- (a) User-defined delegate version ---
    public delegate string BookDelegate(Book b); // non-generic delegate that matches signature Func<Book,string>

    public static class LibraryEngine
    {
        public static void ProcessBooks(List<Book> bList, BookDelegate fPtr)
        {
            foreach (Book B in bList)
                Console.WriteLine(fPtr(B));
        }
    }
}
