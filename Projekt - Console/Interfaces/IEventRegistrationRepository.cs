using Projekt___Console.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Projekt___Console.Interfaces
{
    public interface IEventRegistrationRepository
    {
        void Add(EventRegistration newRegistration);
        void Remove(int id);
        EventRegistration? GetById(int id);
        List<EventRegistration> GetAll();
        List<EventRegistration> GetByEventId(int eventId);
        List<EventRegistration> GetByMemberId(int memberId);
    }
}
