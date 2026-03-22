using System.ComponentModel;

namespace The_Phone_Book
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person p1 = new Person("Anders", "anders@andersen.dk", "55555555");
            Person p2 = new Person("Fie", "fie@andersen.dk", "44444444");
            PhoneBook book = new PhoneBook();
            book.AddPerson(p1);
            book.AddPerson(p2);

            Console.WriteLine(book.Search(p1.Number));
            book.OverWrite(p1, "Andy", "andy@andy.dk", "33333333");
            Console.WriteLine(book.Search(p1.Number));


        }
    }
}
