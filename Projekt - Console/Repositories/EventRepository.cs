using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Projekt___Console.Interfaces;
using Projekt___Console.Models;
using Projekt___Console.Exceptions;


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
        public void Update (Event newEvent)
        {
            if (!_events.ContainsKey(newEvent.ID))
            {
                throw new EventNotFoundException("Event is not found and does not exist");
            }
            _events[newEvent.ID] = newEvent;
        }
        public Event? GetById(int id)
        {
            _events.TryGetValue(id, out Event? ev);
            return ev;
        }
        public List <Event> GetAll()
        {
            return _events.Values.ToList();
        }
    }
}
