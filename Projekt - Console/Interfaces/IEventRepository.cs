using System;
using System.Collections.Generic;
using System.Text;

namespace Projekt___Console.Interfaces
{
    public interface IEventRepository
    {
        int ID { get; }
        string Name { get; }
        string Description { get; }
        DateTime EventDate { get; }
        string Location { get; }
        int MaxParticipants { get; }

        void UpdateInfo(string name, string description, DateTime eventDate, string location, int maxParticipants);
        bool CheckCapacity(int currentRegistrationCount);




    }
}
