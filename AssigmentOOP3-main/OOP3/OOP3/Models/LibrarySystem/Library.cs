using MakennOOP3.Models.LibrarySystem.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MakennOOP3.Models.LibrarySystem
{
    internal class Library
    {
        private List<Book> books = new List<Book>();

        public void AddBook(Book book)
        {
            books.Add(book);
        }

        // Indexer بحث عن كتاب بالعنوان
        public Book this[string title]
        {
            get
            {
                foreach (var book in books)
                {
                    if (book.Title == title)
                        return book;
                }
                return null;
            }
        }

        public void ChangeStatus(string title, BookStatus newStatus)
        {
            Book book = this[title]; //   indexer 
            if (book != null)
            {
                book.Status = newStatus;
                Console.WriteLine($"Status of '{title}' changed to {newStatus}");
            }
            else
            {
                Console.WriteLine($"Book '{title}' not found!");
            }
        }

        public void ShowBooksByStatus(BookStatus status)
        {
            Console.WriteLine($"Books with status {status}:");
            foreach (var book in books)
            {
                if (book.Status == status)
                    book.ShowInfo();
            }
        }
    }
}
