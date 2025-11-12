using System;

namespace Library.Common
{

    public static class Extensions
    {
        public static void PrintUpper(this Book book)
        {
            Console.WriteLine(book.Title.ToUpper());
        }
    }
}
