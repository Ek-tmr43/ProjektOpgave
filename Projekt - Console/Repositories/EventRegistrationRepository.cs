using System;
using System.Collections.Generic;
using System.Text;
using Projekt___Console.Models;
using Projekt___Console.Interfaces;
using Projekt___Console.Exceptions;

namespace Projekt___Console.Repositories
{
    // Klassen styrer tilmeldinger til klubbens begivenheder.
    public class EventRegistrationRepository : IEventRegistrationRepository
    {
        // Her gemmes alle tilmeldinger, så de kan findes og administreres senere.

        private Dictionary<int, EventRegistration> _registrations =
            new Dictionary<int, EventRegistration>();
        
        //Bruges til at hente oplysninger om medlemmer og begivenheder.

        private IMemberRepository _memberRepository;
        private IEventRepository _eventRepository;

        // Konstruktøren modtager de to repositories udefra.

        public EventRegistrationRepository( IMemberRepository memberRepository, IEventRepository eventRepository)
        {
            _memberRepository = memberRepository;
            _eventRepository = eventRepository;
        }

        // Tilmelder et medlem til en begivenhed.
        // Metoden kaster en exception, hvis tilmeldingen ikke er gyldig.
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

            // Alle kontroller er bestået, så tilmeldingen gemmes.

            _registrations.Add(newRegistration.ID, newRegistration);
        }

        // Fjerner en tilmelding ud fra ID.
        // Kaster en exception, hvis tilmeldingen ikke findes.
        public void Remove ( int id)
        {
            if (!_registrations.ContainsKey(id))
            {
                throw new EventNotFoundException("Registration not found");
            }
            _registrations.Remove(id);
        }

        // Finder en tilmelding ud fra ID.
        // Returnerer null, hvis tilmeldingen ikke findes.
        public EventRegistration? GetById(int id)
        {
            if (_registrations.ContainsKey(id))
            {
                return _registrations[id];
            }
            return null;
        }

        // Returnerer alle tilmeldinger.

        public List <EventRegistration> GetAll()
        {
            return new List<EventRegistration>(_registrations.Values);
        }

        // Returnerer alle tilmeldinger til en bestemt begivenhed.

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

        // Returnerer alle tilmeldinger for et bestemt medlem.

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
