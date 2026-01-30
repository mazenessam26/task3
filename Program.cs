using ConsoleApp1.models;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq.Expressions;

namespace ConsoleApp1
{
    
    internal class Program
    {
        

        



        static void Main(string[] args)
            
        {
            Library library = new Library();

            // Adding books to the library
            library.AddBook(new Book("The Great Gatsby", "F. Scott Fitzgerald", "9780743273565"));
            library.AddBook(new Book("To Kill a Mockingbird", "Harper Lee", "9780061120084"));
            library.AddBook(new Book("1984", "George Orwell", "9780451524935"));

            // Searching and borrowing books
            Console.WriteLine("Searching and borrowing books...");
            library.BorrowBook("The Great Gatsby");
            library.BorrowBook("1984");
            library.BorrowBook("Harry Potter"); // This book is not in the library

            // Returning books
            Console.WriteLine("\nReturning books...");
            library.ReturnBook("The Great Gatsby");
            library.ReturnBook("Harry Potter"); // This book is not borrowed

            

            Console.WriteLine("\n #################################################################");
            Console.WriteLine("the school program: \n");

            student s1 = new student("Mazen");
            student s2 = new student("Essam");

            course c1 = new course(name: "Math101", instructor: "Mr. Mohamed Ahmed");
            course c2 = new course(name: "ARAB301", instructor: "Mr. Youssef Ali");

            school s = new school();

            s.AddCourse(c1);
            s.AddCourse(c2);

            s.AddStudent(s1);
            s.AddStudent(s2);

            s.EnrollStudentInCourse(s1.id, c1.name);

            s.EnrollStudentInCourse(s2.id, c1.name);
            s.EnrollStudentInCourse(s2.id, c2.name);

            s.EnrollStudentInCourse("not avaliable id", c2.name);

            s.DisplayAllStudents();
            s.DisplayAllCourses();

            Console.ReadLine();

        }
    }
}