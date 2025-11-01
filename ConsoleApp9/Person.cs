using System;

namespace ConsoleApp9
{
    public class Person
    {
        private string _name;
        private string _surname;
        private int _age;

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Name is required.");
                if (value.Length < 3 || value.Length > 30) throw new ArgumentException("Name length must be between 3 and 30.");
                if (!char.IsUpper(value[0])) throw new ArgumentException("Name must start with an uppercase letter.");
                _name = value;
            }
        }

        public string Surname
        {
            get => _surname;
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Surname is required.");
                if (value.Length < 3 || value.Length > 35) throw new ArgumentException("Surname length must be between 3 and 35.");
                if (!char.IsUpper(value[0])) throw new ArgumentException("Surname must start with an uppercase letter.");
                _surname = value;
            }
        }

        public int Age
        {
            get => _age;
            set
            {
             
                if (value < 0) throw new ArgumentException("Age cannot be negative.");
                _age = value;
            }
        }

        public Person(string name, string surname, int age)
        {
            Name = name;
            Surname = surname;
            Age = age;
        }
    }
}