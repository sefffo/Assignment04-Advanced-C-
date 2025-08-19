using Assignment04_Advanced_C_.Classes;

namespace Assignment04_Advanced_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region part 1 
            List<Book> books = new List<Book>
            {
                new Book("111-AAA", "C# Basics", "John Doe", new DateTime(2020, 1, 1), 200m),
                new Book("222-BBB", "Advanced C#", "Jane Smith", new DateTime(2022, 5, 12), 300m),
                new Book("333-CCC", "ASP.NET Core", "Ahmed Ali", new DateTime(2023, 10, 10), 400m)
            };

            List<Book> boo = new List<Book>();
            LibararyEngine.ProcessBooks(books, BookFunctions.GetTitle);
            //LibararyEngine.ProcessBooks(books, BookFunctions.GetISBN);
            LibararyEngine.ProcessBooks(books, delegate (Book b) { return b.ISBN; });

            LibararyEngine.ProcessBooks(books, b => b.PublicationDate);
            #endregion


            #region part 2

            #endregion 
        }
    }
}
