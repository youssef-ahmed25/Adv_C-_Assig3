namespace Adv_C__Assig3
{
    //public delegate string BookDelegate(Book B);
    //BookDelegate? bookfunc;
    //bookfunc =BookFunctions.GetTitle;

    internal class Program
    {
        public delegate string BookDelegate(Book B);
        //BookDelegate? bookfunc = BookFunctions.GetTitle;
        public static BookDelegate bookfunc = BookFunctions.GetTitle;

        static void Main(string[] args)
        {
            #region Assig
            //معرفتش ابعت الليست كان بيظهر فى
            //new Book مشكله 
            //فبعت الاسم عادى فى string
            List<Book> books = new List<Book>
            {
                new Book("12345", "Database_Route", "youssef ahmed" , new DateTime(2003, 2, 3), 150.5),
                new Book("5678910", "C#_Route", "ali ahmed" , new DateTime(2005, 2, 3), 200.5),
                new Book("54321", "AdvC#_Route","ibrahim ahmed" , new DateTime(2006, 2, 3), 250.5)
            };

            LibraryEngine.ProcessBooks(books, bookfunc);

            Console.WriteLine("-------------------------");

            Func<Book, string> fanc = BookFunctions.GetAuthors;
            LibraryEngine.ProcessBooks(books, fanc);

            Console.WriteLine("-------------------------");

            Func<Book, string> fanc2 = delegate (Book b) { return b.isbn; };
            LibraryEngine.ProcessBooks(books, fanc2);

            Console.WriteLine("-------------------------");

            Func<Book, string> fanc3 = (x) => x.PublicationDate.ToString();
            LibraryEngine.ProcessBooks(books, fanc3);

            Console.WriteLine("-------------------------");
            //زياده 
            Func<Book, double> fanc4 = (x) => x.price;
            LibraryEngine.ProcessBooks(books, fanc4);
            #endregion

        }
    }
}
