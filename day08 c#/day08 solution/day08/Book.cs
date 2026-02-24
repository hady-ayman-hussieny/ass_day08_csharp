using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day08
{
    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }

        public Book() : this("Unknown Title", "Unknown Author")
        {
            Console.WriteLine("Default constructor called.");
        }

        public Book(string title) : this(title, "Unknown Author")
        {
            Console.WriteLine("Title-only constructor called.");
        }

        public Book(string title, string author)
        {
            Title = title;
            Author = author;
            Console.WriteLine("Full constructor called.");
        }

        public void Display()
        {
            Console.WriteLine($"Book: '{Title}' by {Author}");
        }
    }
}
