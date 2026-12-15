using System;
using System.Collections.Generic;
using System.Text;

namespace Projekt___Console.Models
{
    public class EventRegistration
    {
        private static int _nextID = 1;
        public int ID { get; private set; }
        public string Name { get; private set; }
        public DateTime RegistrationDate { get; private set; }

        public EventRegistration(string name, DateTime registrationDate )
        {
            ID = _nextID++;
            Name = name;
            RegistrationDate = registrationDate;
        }

        public void Cancel ()
        {
            Console.WriteLine("Registration canselled");
        }

        public override string ToString()
        {
            return $"ID:{ID}\n" +
                $"Name:{Name}\n" +
                $"RegistrationDate:{RegistrationDate}";
        }


    }
}
