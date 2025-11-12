using System;

namespace Library.Common
{
    public class Author : Person
    {
        public string Nationality { get; set; }

        public Author(string name, int age, string nationality)
            : base(name, age)
        {
            Nationality = nationality;
        }

        public override void Introduce()
        {
            Console.WriteLine($"Author {Name} from {Nationality}");
        }
    }
}
