using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentClass
{
    class Student
    {
        public string Name { get; set; }
        public string Gender { get; set; }
        public int Age { get; set; }
        public string Department { get; set; }

        public Student(string name, string gender, int age, string department)
        {
            Name = name;
            Gender = gender;
            Age = age;
            Department = department;
        }

        public override string ToString()
        {
            return $"Name: {Name}, Gender: {Gender}, Age: {Age}, Department: {Department}";
        }
    }
}
