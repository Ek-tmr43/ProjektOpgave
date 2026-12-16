using System;
using System.Collections.Generic;
using System.Text;

namespace Projekt___Console.Models
{
    public class Member
    {
        public int Id { get; internal set;}
        public string Name { get; private set; }
        public string Email { get; private set; }
        public string Phone { get; private set; }

        public Member (string name, string email, string phone, bool isAdmin = false)
        {
           
            Name = name;
            Email = email;
            Phone = phone;
            IsAdmin = isAdmin;
        }
        public void UpdateInfo(string name, string email, string phone)
        {
            Name = name;
            Email = email;
            Phone = phone;
        }
        public bool IsAdmin { get; private set; }

        public override string ToString()
        {
            return $"ID: {Id}\n" +
                $" Name: {Name}\n " +
                $"Email: {Email}\n " +
                $"Phone: {Phone}\n"+
                $"Admin; {IsAdmin}\n"; 
        }

    }
}
