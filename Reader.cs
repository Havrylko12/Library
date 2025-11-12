using System;

namespace Library.Common
{
    public class Reader : Person
    {
        public string MembershipId { get; set; }

        // делегат
        public delegate void BookBorrowedHandler(Book book);

        // подія
        public event BookBorrowedHandler OnBookBorrowed;

        // конструктор
        public Reader(string name, int age, string membershipId)
            : base(name, age)
        {
            MembershipId = membershipId;
        }

        public void BorrowBook(Book book)
        {
            Console.WriteLine($"{Name} borrowed '{book.Title}'");
            OnBookBorrowed?.Invoke(book);
        }

        public override void Introduce()
        {
            Console.WriteLine($"Reader {Name} ({MembershipId}) ready to borrow books!");
        }
    }
}
