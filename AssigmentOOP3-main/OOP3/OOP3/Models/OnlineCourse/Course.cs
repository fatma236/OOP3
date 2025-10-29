using MakennOOP3.Models.OnlineCourse.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MakennOOP3.Models.OnlineCourse
{
    internal class Course
    {
        public string Name { get; set; }
        public string Instructor { get; set;}
        public Level CourseLevel { get; set; }

        public Course(string name, string instructor, Level courseLevel)
        {
            Name = name;
            Instructor = instructor;
            CourseLevel = courseLevel;
        }

        public virtual void ShowInfo() 
        {
            Console.WriteLine($"Course: {Name} Instructor : {Instructor} Leve : {CourseLevel}");
        }
    }
}
