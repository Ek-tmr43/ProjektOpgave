using System;
using System.Collections.Generic;
using System.Text;
using Projekt___Console.Models;

namespace Projekt___Console.Interfaces
{
    public interface IEventRepository
    {
        void Add(Event newEvent);
        void Remove(int id);
        void Update(int id, string name, string description, DateTime eventDate, string location, int maxParticipants, string status, bool isAvailable);
        Event? GetById(int id);
        List<Event> GetAll();
        List<Event> Search(string name);

    }
}
