using System;
using System.Collections.Generic;
using System.Text;

namespace Projekt___Console.Models
{
    public class Member
    {
        private static int nextID = 1;
        public int Id { get; private set;}
        public string Name { get; private set; }
        public string Email { get; private set; }
        public int Phone { get; private set; }

        public Member (string name, string email, int phone)
        {
           
            Name = name;
            Email = email;
            Phone = phone;
            Id = nextID++;
        }
        public void UpdateInfo(string name, string email, int phone)
        {
            Name = name;
            Email = email;
            Phone = phone;
        }

        public override string ToString()
        {
            return $"ID: {Id}\n" +
                $" Name: {Name}\n " +
                $"Email: {Email}\n " +
                $"Phone: {Phone}\n";
        }

    }
}
