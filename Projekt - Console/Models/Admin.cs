using System;
using System.Collections.Generic;
using System.Text;

namespace Projekt___Console.Models
{
    public class Admin
  
   
    {
        private int _id;
        private string _name;
        private int _phone;
        private string _email;

      
        public int ID
        {
            get { return _id; }
            set { _id = value; }
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public int Phone
        {
            get { return _phone; }
            set { _phone = value; }
        }

        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }

        public Admin()
        {
            _name = "";
            _email = "";
        }

        
        public Admin(int id, string name,
                             int phone, string email)
        {
            ID = id;
            Name = name;
            Phone = phone;
            Email = email;
        }

       
        public override string ToString()
        {
            return $"ID: {ID}, Name: {Name}, " +
                   $"Phone: {Phone}, Email: {Email}";
        }
    }
}
