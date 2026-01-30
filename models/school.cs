using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.models
{
    internal class school
    {
        private List<student> students = new List<student>();
        private static List<course> courses = new List<course>();

        public school() { }

        public void AddStudent(student student)
        {
            students.Add(student);
            Console.WriteLine($"student {student.name} added successfully!");
        }
        
        public void AddCourse(course course)
        {
            courses.Add(course);
            Console.WriteLine($"course {course.name} added successfully!");
        }

        public void EnrollStudentInCourse(string studentID, string courseName)
        {
            student s = findStudentById(studentID);
            if (s !=null)
            {
                s.EnrollCourse(courseName);
                
            }
            else
            {
                Console.WriteLine("the student is not found!");
            }
        }

        private student findStudentById(string studentID)
        {
            foreach(student s in students)
            {
                if(s.id == studentID) return s;
            }

            return null;
        }

         public static course findCourseByName(string name)
        {
            foreach (course c in courses)
            {
                if (c.name == name) return c;
            }

            return null;
        }

        public void DisplayAllStudents()
        {
            foreach (student student in students)
            {
                student.DisplayDetails();
            }
        }
        
        public void DisplayAllCourses()
        {
            foreach (course c in courses)
            {
                c.DisplayDetails();
            }
        }
    }
}
