using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Projekt___Console.Interfaces;
using Projekt___Console.Models;
using Projekt___Console.Exceptions;
using Projekt___Console.Repositories;


namespace Projekt___Console.Repositories
{
    public class EventRepository : IEventRepository
    {
        private Dictionary <int, Event> _events = new Dictionary<int, Event>();
        public void Add (Event newEvent)
        {
            if (_events.ContainsKey(newEvent.ID))
            {
                throw new EventAlreadyExistsException("This Event already exists");
            }
            _events.Add(newEvent.ID, newEvent);

        }
        
        public void Remove (int id)
        {
            if (!_events.ContainsKey(id))
            {
                throw new EventNotFoundException("Event is not found and does not exist");
               
            }
            _events.Remove(id);

        }
        public void Update (int id, string name, string description, DateTime eventDate, string location, int maxParticipants, string status,bool isAvailable)
        {
            if (!_events.TryGetValue(id, out Event? ev ))
            {
                throw new EventNotFoundException("Event is not found and does not exist");
            }
            ev.UpdateInfo(name, description, eventDate, location, maxParticipants, status, isAvailable);
        }
        public Event? GetById(int id)
        {
            _events.TryGetValue(id, out Event? ev);
            return ev;
        }

        public List <Event> GetAll()
        {
            List<Event> result = new List<Event>();

                foreach (Event e in _events.Values)
            {
                {
                    result.Add(e);
                }
            }
            return result;
        }
        public List <Event> Search (string name)
        {
            List<Event> result = new List<Event>();
            foreach ( Event e in _events.Values)
            {
                if (e.Name.ToLower().Contains(name.ToLower()))
                {
                    result.Add(e);
                }
            }
            return result;
        }
    }
}
