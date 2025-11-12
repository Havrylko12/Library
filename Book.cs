using System;

namespace Library.Common
{
    public class Book
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; }
        public string Genre { get; set; }
        public Author WrittenBy { get; set; }

        // статичне поле
        public static int BookCount = 0;

        // конструктор
        public Book(string title, string genre, Author author)
        {
            Title = title;
            Genre = genre;
            WrittenBy = author;
            BookCount++; 
        }

        public void ShowInfo()
        {
            Console.WriteLine($"{Title} ({Genre}) - by {WrittenBy.Name}");
        }

        // статичний метод
        public static void ShowBookCount()
        {
            Console.WriteLine($"Total books created: {BookCount}");
        }
    }
}
