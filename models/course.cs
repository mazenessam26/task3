using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.models
{
    internal class course
    {
        public string name {  get; set; }
        public string instructor { get; set; }

        public course(string name, string instructor)
        {
            this.name = name;
            this.instructor = instructor;
        }


        public void DisplayDetails()
        {
            Console.WriteLine($"course name: {name} , course instructor: {instructor}");
        }

    }
}
