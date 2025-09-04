using System;
using System.Collections.Generic;

namespace Advanced4
{
    class Program
    {
        // User-defined delegate
        public delegate string BookDelegate(Book b);

        static void ProcessBooks<T>(List<Book> books, Func<Book, T> func)
        {
            foreach (var b in books)
            {
                Console.WriteLine(func(b));
            }
        }

        static void Main(string[] args)
        {
            var books = new List<Book>()
            {
                new Book("C# in Depth", "Jon Skeet", "12345", new DateTime(2019, 3, 23)),
                new Book("CLR via C#", "Jeffrey Richter", "67890", new DateTime(2012, 5, 10))
            };

            Console.WriteLine("--- Using User-defined delegate ---");
            BookDelegate titleDelegate = BookFunctions.GetTitle;
            foreach (var b in books)
                Console.WriteLine(titleDelegate(b));

            Console.WriteLine("--- Using Func delegate (Author) ---");
            ProcessBooks(books, BookFunctions.GetAuthor);

            Console.WriteLine("--- Using Anonymous method (ISBN) ---");
            ProcessBooks(books, delegate(Book b) { return b.ISBN; });

            Console.WriteLine("--- Using Lambda (Publication Date) ---");
            ProcessBooks(books, b => b.PublicationDate);
        }
    }
}
