using System;

namespace Advanced4
{
    public static class BookFunctions
    {
        public static string GetTitle(Book b) => b.Title;
        public static string GetAuthor(Book b) => b.Author;
        public static string GetISBN(Book b) => b.ISBN;
        public static DateTime GetPublicationDate(Book b) => b.PublicationDate;
    }
}
