using MakennOOP3.Models.LibrarySystem;
using MakennOOP3.Models.LibrarySystem.Enums;
using MakennOOP3.Models.OnlineCourse;
using MakennOOP3.Models.OnlineCourse.Enums;
using MakennOOP3.Models.SmartHome;
using MakennOOP3.Models.SmartHome.Enums;
using MakennOOP3.Models.TicketBooking;
using MakennOOP3.Models.TicketBooking.Enums;
using MakennOOP3.Models.TrackerApplication;
using MakennOOP3.Models.TrackerApplication.Enums;

namespace MakennOOP3
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //1//--------------------------------------------------------------------------------------------------
            //TicketSystem system = new TicketSystem(); 

            //// إنشاء التذاكر
            //system.AddTicket(new Ticket("Concert", "A12", TicketType.VIP));
            //system.AddTicket(new Ticket("Festival", "A13", TicketType.Regular));
            //system.AddTicket(new Ticket("Theater", "D01", TicketType.VIP));
            //system.AddTicket(new Ticket("Football", "B10", TicketType.Regular));
            //system.AddTicket(new Ticket("Comedy Show", "C05", TicketType.Backstage));



            //Ticket t = system["A12"];
            //if (t != null)
            //    Console.WriteLine($"Event: {t.EventName}, Type: {t.Type}");

            //system.CountTicketsByType();









            //2---------------------------------------------------------------------------------------------------------------
            //CourseCatalog catalog = new CourseCatalog();

            //catalog.AddCourse(new VideoCourse(".NET", "Fatima", Level.Advanced, 5));
            //catalog.AddCourse(new VideoCourse("C#", "Leema", Level.Beginner, 3.5));

            //Console.WriteLine("Beginner Courses:");
            //foreach (var course in catalog[Level.Beginner])
            //{
            //    course.ShowInfo();
            //}

            //Console.WriteLine("Intermediate Courses:");
            //foreach (var course in catalog[Level.Intermediate])
            //{
            //    course.ShowInfo();
            //}

            //Console.WriteLine("Advanced Courses:");
            //foreach (var course in catalog[Level.Advanced])
            //{
            //    course.ShowInfo();

            //}








            //3----------------------------------------------------------------------------------------------------------------------
            //SmartHome home = new SmartHome();

            //// تشغيل 
            //home[deviceType.Light].TurnOn();
            //home[deviceType.Fan].TurnOn();

            //// إيقاف 
            //home[deviceType.AC].TurnOff();
            //home[deviceType.Heater].TurnOff();


            //// عرض حالة كل جهاز
            //Console.WriteLine("Device Status:");
            //home[deviceType.Light].ShowStatus();
            //home[deviceType.Fan].ShowStatus();
            //home[deviceType.AC].ShowStatus();
            //home[deviceType.Heater].ShowStatus();







            //4-----------------------------------------------------------------------------------------------------------------------


            //Library library = new Library();

            //library.AddBook(new Book("C#", "Fatma", BookStatus.Available));
            //library.AddBook(new Book("OOP", "Younis", BookStatus.CheckedOut));
            //library.AddBook(new Book("Java", "Heba", BookStatus.Reserved));
            //library.AddBook(new Book("Design", "Reem", BookStatus.Available));
            //library.AddBook(new Book("Mobile Development", "Hawid", BookStatus.Available));

            //library.ShowBooksByStatus(BookStatus.Available);

            //library.ChangeStatus("C# Basics", BookStatus.CheckedOut);

            //library.ShowBooksByStatus(BookStatus.Reserved);

            //Book foundBook = library["OOP"];
            //Console.WriteLine("Search result:");
            //foundBook?.ShowInfo(); // في حالة الكتاب موجود يعرض






            //5---------------------------------------------------------------------------------------------------------------------------



        }
    }
    }
    


    
    

