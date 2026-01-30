using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.models
{
    internal class student
    {
        public string id {  get; set; }
        public string name { get; set; }
        private List<course> courses = new List<course>();

        public student(string name) 
        {
            Guid newGuid = Guid.NewGuid();
            this.id = newGuid.ToString();
            this.name = name;
        }

        public void EnrollCourse(string courseName)
        {
            course c = school.findCourseByName(courseName);
            if(c != null)
            {
                courses.Add(c);
                Console.WriteLine($"successful enrollment to {courseName}");
            }
            else
            {
                Console.WriteLine("No course with this name found!");
            }
        }

       

        public void DisplayDetails()
        {
            Console.WriteLine($"student name: {name} , id: {id} , courses: \n");
            for (int i = 0; i < courses.Count; i++)
            {
                Console.WriteLine($"{courses[i].name}\n");
            }
        }
    }
}
