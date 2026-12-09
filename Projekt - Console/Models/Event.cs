using System;
using System.Collections.Generic;
using System.Text;

namespace Projekt___Console.Models
{
    public class Event
    {
        private static int _nextID = 1;
        public int ID { get; set; }
        public string Name { get; set; } 
        public string Description { get; set; } 
        public DateTime EventDate { get; set; }
        public string Location { get; set; } 
        public int MaxParticipants { get; set; }

        public Event (string name, string description, DateTime eventDate, string location, int maxParticipants)
        {
            ID= _nextID++;
            Name = name;
            Description = description;
            EventDate = eventDate;
            Location = location;
            MaxParticipants = maxParticipants;
        }

        public void UpdateInfo (string name, string description, DateTime eventDate, string location, int maxParticipants)
        {
            Name = name;
            Description = description;
            EventDate = eventDate;
            Location = location;
            MaxParticipants = maxParticipants;
        }
        public override string ToString()
        {
            return $" ID:{ID}n"+
                $" Name:{ Name}/n"+
                $" EventDate: { EventDate}/n"+
                $"Description: { Description}/n"+
                $" Location:{ Location} /n"+
                $"Max Participants:{ MaxParticipants}";
        }
       
        
    }

}
