using System;
using System.Linq;

namespace ConsoleApp9
{
    public class User
    {
        public string Username { get; private set; }
        private int _age;
        public int Age
        {
            get => _age;
            private set
            {
                if (value < 0) throw new ArgumentException("Age cannot be negative.");
                _age = value;
            }
        }

        private string _password;
        public string Password
        {
            get => _password;
            private set
            {
                if (string.IsNullOrEmpty(value)) throw new ArgumentException("Password cannot be empty.");
                if (value.Length < 8) throw new ArgumentException("Password must be at least 8 characters long.");
                if (!HasUpper(value) || !HasDigit(value)) throw new ArgumentException("Password must contain at least one uppercase letter and one digit.");
                _password = value;
            }
        }

        public User(string username, int age, string password)
        {
            if (string.IsNullOrWhiteSpace(username)) throw new ArgumentException("Username is required.");
            Username = username;
            Age = age;
            Password = password;
        }

        private bool HasUpper(string s) => s.Any(char.IsUpper);
        private bool HasDigit(string s) => s.Any(char.IsDigit);
    }
}