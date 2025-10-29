using MakennOOP3.Models.OnlineCourse.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MakennOOP3.Models.OnlineCourse
{
    internal class CourseCatalog
    {
        private List<Course> courses = new List<Course>();

        public void AddCourse(Course course)
        {
            courses.Add(course);
        }

        // indexer
        public List<Course> this[Level level]
        {
            get
            {
                List<Course> result = new List<Course>();
                foreach (var course in courses)
                {
                    if (course.CourseLevel == level)
                    {
                        result.Add(course);
                    }
                }
                return result;
            }
        }
    }
}
