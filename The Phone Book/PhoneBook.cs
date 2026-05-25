using System;
using System.Collections.Generic;
using System.Text;

namespace The_Phone_Book
{
    public static class PhoneBook
    {
        private static readonly Dictionary<string,Person> phonebook = new Dictionary<string, Person>();

        public static void AddPerson(Person p)
        {
            phonebook.Add(p.Number, p);
        }

        public static void RemovePerson(Person p)
        {
            phonebook.Remove(p.Number);
        }
        public static Person Search(string number)
        {
            phonebook.TryGetValue(number, out Person person);
            return person;
            
        }
        public static Person Searchh(string number)
        {
            if (phonebook.ContainsKey(number))
            {
                return phonebook[number];
            }
            else
            {
                throw new Exception("Nummeret du indtastede findes ikke i telefonbogen");
                return null;
            }
        }
        public static void ClearBook()
        {
            phonebook.Clear();
        }
        public static void GetAll()
        {
            foreach (var item in phonebook)
            {
                Console.WriteLine(item);
            }
        }
        
    }
}
