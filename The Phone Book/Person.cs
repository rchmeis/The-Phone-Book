using System;
using System.Collections.Generic;
using System.Text;

namespace The_Phone_Book
{
    internal class Person
    {
        private string _name;
        private string _email;
        private string _number;

        public Person(string name, string email, string number)
        {
            _name = name;
            _email = email;
            _number = number;
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }
        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }
        public string Number
        {
            get { return _number; }
            set { _number = value; }
        }

        public override string ToString()
        {
            return $"Name: {_name:10} E-mail: {_email:10} Number: {_number}";
        }
        
        
    }
}
