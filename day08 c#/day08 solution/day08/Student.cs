using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day08
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Grade { get; set; }

        // Standard Constructor
        public Student(int id, string name, double grade)
        {
            Id = id;
            Name = name;
            Grade = grade;
        }

        // Copy Constructor (Deep Copy)
        public Student(Student other)
        {
            this.Id = other.Id;
            this.Name = other.Name;
            this.Grade = other.Grade;
        }

        public void Display(string label)
        {
            Console.WriteLine($"{label} -> ID: {Id}, Name: {Name}, Grade: {Grade}");
        }
    }
}
