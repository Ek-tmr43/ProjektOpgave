using System;
using System.Collections.Generic;
using System.Text;

namespace Projekt___Console.Models
{
    public class Event
    {
        private static int _nextID = 1;
        public int ID { get; private set; }
        public string Name { get; private set; } 
        public string Description { get; private set; } 
        public DateTime EventDate { get;  private set; }
        public string Location { get; private set; } 
        public int MaxParticipants { get; private set; }
        public string Status { get; private set; }
        public bool IsAvailable { get; private set; } = true;

        public Event (string name, string description, DateTime eventDate, string location, int maxParticipants, string status, bool isAvailble)
        {
            ID= _nextID++;
            Name = name;
            Description = description;
            EventDate = eventDate;
            Location = location;
            MaxParticipants = maxParticipants;
            Status = status;
            IsAvailable = isAvailble;
        }

        public void UpdateInfo (string name, string description, DateTime eventDate, string location, int maxParticipants, string status, bool isAvailble)
        {
            Name = name;
            Description = description;
            EventDate = eventDate;
            Location = location;
            MaxParticipants = maxParticipants;
            Status = status;
            IsAvailable = isAvailble;
        }
        public override string ToString()
        {
            return $" ID:{ID}\n" +
                $" Name:{Name}\n" +
                $" EventDate: {EventDate}\n" +
                $"Description: {Description}\n" +
                $" Location:{Location} \n" +
                $"Max Participants:{MaxParticipants}" +
                $"Status:{Status}\n" +
                $"Is Available:{IsAvailable}";
        }
       
        
    }

}
