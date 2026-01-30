using System.Diagnostics;
using System.Linq.Expressions;

namespace ConsoleApp1
{
    public class Book
    {
        string title;
        string author;
        string isbn;
        bool availability;
        public bool borrowed { get; set; }
        public bool returned { get; set; }

        public Book(string title, string author, string isbn, bool availability = true)
        {
            this.title = title;
            this.author = author;
            this.isbn = isbn;
            this.availability = availability;
        }

        public string getTitle() { return title; }
        public string getAuthor() { return author; }
        public string getISBN() { return isbn; }
        public bool getAvailability() { return availability; }


        public void setTitle(string title) { this.title = title; }
        public void setAuthor(string author) { this.author = author; }
        public void setISBN(string isbn) { this.isbn = isbn; }
        public void setAvailability(bool availability) { this.availability = availability; }

    }
}
