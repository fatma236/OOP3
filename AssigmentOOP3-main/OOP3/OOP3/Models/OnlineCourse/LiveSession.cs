using MakennOOP3.Models.OnlineCourse.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MakennOOP3.Models.OnlineCourse
{
    internal class LiveSession : Course
    {
        public DateTime Schedule { get; set; }

        public LiveSession(string name, string instructor, Level level, DateTime schedule)
            : base(name, instructor, level)
        {
            Schedule = schedule;
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Live {Name} by {Instructor}, Level: {CourseLevel}, Schedule: {Schedule}");
        }
    }
}
