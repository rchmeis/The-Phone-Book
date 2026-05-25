using System.Collections.Concurrent;
using System.ComponentModel;

namespace The_Phone_Book
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person p1 = new Person("Anders", "anders@andersen.dk", "55555555");
            Person p2 = new Person("Fie", "fie@andersen.dk", "44444444");
            Person p3 = new Person("Rana", "rana@email.dk", "67543492");         

            PhoneBook.AddPerson(p1);
            PhoneBook.AddPerson(p2);
            PhoneBook.AddPerson(p3);
            PhoneBook.GetAll();
            PhoneBook.RemovePerson(p3);
            PhoneBook.GetAll();
            try
            {
                PhoneBook.Searchh("30276013");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }



        }
    }
}
