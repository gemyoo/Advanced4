using System;

namespace Advanced4
{
    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public DateTime PublicationDate { get; set; }

        public Book(string title, string author, string isbn, DateTime pubDate)
        {
            Title = title;
            Author = author;
            ISBN = isbn;
            PublicationDate = pubDate;
        }

        public override string ToString()
        {
            return $"Title: {Title}, Author: {Author}, ISBN: {ISBN}, Published: {PublicationDate.ToShortDateString()}";
        }
    }
}
