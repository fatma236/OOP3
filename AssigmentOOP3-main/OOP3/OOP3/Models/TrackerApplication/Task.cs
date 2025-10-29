using MakennOOP3.Models.TrackerApplication.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MakennOOP3.Models.TrackerApplication
{
     class Task
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public TaskPriority Priority { get; set; }
        public bool IsCompleted { get; set; }

        public Task(string title, string description, TaskPriority priority)
        {
            Title = title;
            Description = description;
            Priority = priority;
            IsCompleted = false;
        }
    }
}
