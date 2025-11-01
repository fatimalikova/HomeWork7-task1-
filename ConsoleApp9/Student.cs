using System;

namespace ConsoleApp9
{
    public class Student : Person
    {
        private int _point;
        public int Point
        {
            get => _point;
            set
            {
                if (value < 0 || value > 100) throw new ArgumentException("Point must be between 0 and 100.");
                _point = value;
            }
        }

        public string GroupNo { get; set; }

        public string FullName => Name + " " + Surname;

        public Student(string name, string surname, int age, int point) : base(name, surname, age)
        {
            Point = point;
        }
    }
}