using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Linq.Expressions;



namespace ConsoleApp1
{
    public class Library
    {
        private List<Book> books = new List<Book>();

        public Library()
        {
            
        }

        public void AddBook(Book book) { books.Add(book); }

        public Book SearchBook(string title) 
        { 
            for(int i = 0; i < books.Count; i++)
            {
                if (books[i].getTitle() == title)
                {
                    return books[i];
                    
                }
            }
            return null;
        }

        public void BorrowBook(string title) 
        {
            Book book = SearchBook(title);
            if(book == null || book.getAvailability() == false )
                Console.WriteLine($"{title} is already borrowed or not found");
            else
            {
                book.borrowed = true;
                Console.WriteLine($"the book {title} is borrowed successfully");
            }
                
        }
        public void ReturnBook(string title)
        {
            Book book = SearchBook(title);
            if (book == null || book.getAvailability() == false)
                Console.WriteLine($"{title} is already borrowed or not found");
            else
            {
                book.returned = true;
                Console.WriteLine($"the book {title} is returned successfully");
            }

        }

    }
}
