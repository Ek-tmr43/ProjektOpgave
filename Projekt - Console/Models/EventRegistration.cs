using System;
using System.Collections.Generic;
using System.Text;

namespace Projekt___Console.Models
{
    public class EventRegistration
    {
        private static int _nextID = 1;
        public int ID { get; private set; }
        public int MemberID { get; private set; }
        public int EventID { get; private set; }
        public DateTime RegistrationDate { get; private set; }

        public EventRegistration (int memberID,int eventID, DateTime registrationDate)
        {
            ID = _nextID++;
            MemberID = memberID;
            EventID = eventID;
            RegistrationDate = registrationDate;
        }


        //// Metoden viser en besked, når en tilmelding bliver aflyst.

        public void Cancel ()
        {
            Console.WriteLine("Registration canselled");
        }

        public override string ToString()
        {
            return $"ID:{ID}\n" +
                $"Member ID:{MemberID}\n" +
                $"Event ID:{EventID}\n"+
                $"RegistrationDate:{RegistrationDate}";
        }


    }
}
