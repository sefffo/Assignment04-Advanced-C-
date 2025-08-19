using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment04_Advanced_C_.Classes
{
    public class Book
    {
        public string ISBN { get; set; }
        public string Title { get; set; }
        public string Authors { get; set; }
        public DateTime PublicationDate { get; set; }
        public decimal Price { get; set; }
        public Book(string iSBN, string title, string authors, DateTime publicationDate, decimal price)
        {
            ISBN = iSBN;
            Title = title;
            Authors = authors;
            PublicationDate = publicationDate;
            Price = price;
        }
        public override string ToString()
        {
            return $"{ISBN} , {Title} , {Authors} ,{PublicationDate} , {Price} ";
        }
    }
    public delegate object BookDelegate(Book b);
    public static class BookFunctions
    {
        public static string GetTitle(Book b) => b.Title;
        public static string GetISBN(Book b) => b.ISBN;
        public static DateTime GetPublicationDate(Book b) => b.PublicationDate;

    }
    public class LibararyEngine
    {
        public static void ProcessBooks(List<Book> blist, Func<Book, object> func)
        {
            foreach (var book in blist)
            {
                Console.WriteLine(func(book));
            }

        }
        //public List<Book> books;
        //acept delegate that take the functoion
        //public static void ProcessBooks(List<Book> Blist, BookDelegate del)
        //{
        //    foreach (Book book in Blist)
        //    {
        //        Console.WriteLine(del(book));
        //    }

        //}


    }

}
