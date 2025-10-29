using MakennOOP3.Models.LibrarySystem.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MakennOOP3.Models.LibrarySystem
{
    internal class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public BookStatus Status { get; set; }

        public Book(string title, string author, BookStatus status)
        {
            this.Title = title;
            this.Author = author;
            this.Status = status;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Title: {Title}, Author: {Author}, Status: {Status}");
        }
    }
}
