using System;

namespace Library.Common
{
    public class Date
    {
        public DateTime BorrowedAt { get; set; }
        public DateTime DueDate { get; set; }

        public Date(DateTime borrowedAt, DateTime dueDate)
        {
            BorrowedAt = borrowedAt;
            DueDate = dueDate;
        }

        public int DaysRemaining()
        {
            return (DueDate - DateTime.Now).Days;
        }
    }
}
