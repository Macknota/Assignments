using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection.Metadata;
using System.Runtime.Intrinsics.X86;
using static System.Reflection.Metadata.BlobBuilder;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AssAd04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var books = new List<Book>
            {
                new Book("123", "C# in Depth", new[] {"Jon Skeet"}, new DateTime(2019,3,1), 59.99m),
                new Book("456", "CLR via C#", new[] {"Jeffrey Richter"}, new DateTime(2012,6,10), 49.99m)
            };

            Console.WriteLine("=== Part 1: print book + BookFunctions calls ===");
            Console.WriteLine(books[0]);
            Console.WriteLine(BookFunctions.GetTitle(books[0]));
            Console.WriteLine(BookFunctions.GetAuthors(books[0]));
            Console.WriteLine(BookFunctions.GetPrice(books[0]));
            Console.WriteLine();

            Console.WriteLine("=== Part 2: ProcessBooks examples ===");

            // (a) User Defined Delegate (BookDelegate)
            Console.WriteLine("-- (a) User-defined delegate (GetTitle) --");
            LibraryEngine.ProcessBooks(books, BookFunctions.GetTitle); // method-group converts to BookDelegate

            // (b) Built-in delegate (Func<Book,string>) using GetAuthors
            Console.WriteLine("-- (b) Built-in Func (GetAuthors) --");
            LibraryEngine2.ProcessBooks(books, BookFunctions.GetAuthors);

            // (c) Anonymous Method (GetISBN)
            Console.WriteLine("-- (c) Anonymous method (ISBN) --");
            LibraryEngine2.ProcessBooks(books, delegate (Book b) { return b.ISBN; });

            // (d) Lambda Expression (GetPublicationDate)
            Console.WriteLine("-- (d) Lambda expression (PubDate) --");
            LibraryEngine2.ProcessBooks(books, b => b.PublicationDate.ToShortDateString());
        }
    }

}
