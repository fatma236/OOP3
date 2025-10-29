using MakennOOP3.Models.OnlineCourse.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MakennOOP3.Models.OnlineCourse
{
    internal class VideoCourse : Course
    {
        public double Duration { get; set; }

        public VideoCourse(string name, string instructor, Level level, double duration)
        : base(name, instructor, level)
        {
            Duration = duration;
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Video{Name} by {Instructor} level : {CourseLevel} Duration: {Duration} hours");
        }
    }

}
