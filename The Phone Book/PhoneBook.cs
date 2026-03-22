using System;
using System.Collections.Generic;
using System.Text;

namespace The_Phone_Book
{
    internal class PhoneBook
    {
        private Dictionary<string, Person> _people = new Dictionary<string, Person>();
        public Dictionary<string, Person> People
        {
            get => _people;
            set => _people = value;

        }
        public void AddPerson(Person p)
        {
            People.Add(p.Number, p);
        }

        public void RemovePerson(Person p)
        {
            People.Remove(p.Number);
        }

        public Person Search(string number)
        {
            return People[number];

        }

        public void OverWrite(Person p, string name, string email, string number)
        {
            if (People.ContainsKey(p.Number))
            {
                People[p.Number] = new Person(name, email, number);
            }
        }
        public void Clear()
        {
            People.Clear();
        }
        
    }
}
