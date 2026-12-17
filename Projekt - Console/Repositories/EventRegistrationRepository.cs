using System;
using System.Collections.Generic;
using System.Text;
using Projekt___Console.Models;
using Projekt___Console.Interfaces;
using Projekt___Console.Exceptions;

namespace Projekt___Console.Repositories
{
    public class EventRegistrationRepository : IEventRegistrationRepository
    {
        private Dictionary<int, EventRegistration> _registrations =
            new Dictionary<int, EventRegistration>();

        private IMemberRepository _memberRepository;
        private IEventRepository _eventRepository;

        public EventRegistrationRepository( IMemberRepository memberRepository, IEventRepository eventRepository)
        {
            _memberRepository = memberRepository;
            _eventRepository = eventRepository;
        }
        public void Add (EventRegistration newRegistration)
        {
            if (_memberRepository.GetById(newRegistration.MemberID)==null)
            {
                throw new MemberNotFoundException("Member not found");
            }

            Event? selectedEvent = _eventRepository.GetById(newRegistration.EventID);
            if (selectedEvent ==null)
            {
                throw new EventNotFoundException("Event not found");
            }
            if (!selectedEvent.IsAvailable)
            {
                throw new EventNotAvailableException("Event is not available for registration");
            }
           

            foreach (EventRegistration registration in _registrations.Values)
            {
                if (registration.MemberID== newRegistration.MemberID && registration.EventID == newRegistration.EventID)
                    {
                    throw new EventRegistrationAlreadyExistsException("Member is already registered for this event");
                    }
            }
            int registeredCount = GetByEventId(newRegistration.EventID).Count;
            if (registeredCount>= selectedEvent.MaxParticipants)
            {
                throw new EventFullyBookedException("Event is fully booked");
            }


            _registrations.Add(newRegistration.ID, newRegistration);
        }
        public void Remove ( int id)
        {
            if (!_registrations.ContainsKey(id))
            {
                throw new EventNotFoundException("Registration not found");
            }
            _registrations.Remove(id);
        }
        public EventRegistration? GetById(int id)
        {
            if (_registrations.ContainsKey(id))
            {
                return _registrations[id];
            }
            return null;
        }
        public List <EventRegistration> GetAll()
        {
            return new List<EventRegistration>(_registrations.Values);
        }
        public List <EventRegistration>GetByEventId(int eventId)
        {
            List<EventRegistration> result = new List<EventRegistration>();

            foreach ( EventRegistration registration in _registrations.Values)
            {
                if (registration.EventID==eventId)
                {
                    result.Add(registration);
                }
            }
            return result;
        }
        public List <EventRegistration>GetByMemberId( int memberId)
        {
            List<EventRegistration> result = new List<EventRegistration>();
            
            foreach ( EventRegistration registration in _registrations.Values)
            {
                if ( registration.MemberID == memberId)
                {
                    result.Add(registration);
                }
            }
            return result;
        }
    }
}
