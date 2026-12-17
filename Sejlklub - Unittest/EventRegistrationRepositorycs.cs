
using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Projekt___Console.Models;
using Projekt___Console.Repositories;
using Projekt___Console.Exceptions;

namespace Sejlklub___Unittest
{
    [TestClass]
    public class EventRegistrationRepositoryUnitTest
    {
        private MemberRepository memberRepository = new MemberRepository();
        private EventRepository eventRepository = new EventRepository();
        private EventRegistrationRepository repository;

        public EventRegistrationRepositoryUnitTest()
        {
            repository = new EventRegistrationRepository(
                memberRepository, eventRepository);
        }

        private Member CreateMember()
        {
            Member member = new Member(
                "Tulay",
                "tulay@test.dk",
                "12345678");

            memberRepository.Add(member);
            return member;
        }

        private Event CreateEvent()
        {
            Event newEvent = new Event(
                "Summer Party",
                "Summer Event",
                DateTime.Now,
                "Holbaek",
                20,
                "Planned",
                true);

            eventRepository.Add(newEvent);
            return newEvent;
        }

        [TestMethod]
        public void TestAddRegistration()
        {
            // Arrange
            Member member = CreateMember();
            Event newEvent = CreateEvent();

            EventRegistration registration = new EventRegistration(
                member.Id, newEvent.ID, DateTime.Now);

            // Act
            repository.Add(registration);

            // Assert
            Assert.AreEqual(1, repository.GetAll().Count);
        }

        [TestMethod]
        public void TestRemoveRegistration()
        {
            // Arrange
            Member member = CreateMember();
            Event newEvent = CreateEvent();

            EventRegistration registration = new EventRegistration(
                member.Id, newEvent.ID, DateTime.Now);

            repository.Add(registration);

            // Act
            repository.Remove(registration.ID);

            // Assert
            Assert.AreEqual(0, repository.GetAll().Count);
        }

        [TestMethod]
        public void TestGetById()
        {
            // Arrange
            Member member = CreateMember();
            Event newEvent = CreateEvent();

            EventRegistration registration = new EventRegistration(
                member.Id, newEvent.ID, DateTime.Now);

            repository.Add(registration);

            // Act
            EventRegistration? result =
                repository.GetById(registration.ID);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(member.Id, result.MemberID);
        }

        [TestMethod]
        public void TestGetAll()
        {
            // Arrange
            Member member1 = CreateMember();
            Member member2 = CreateMember();
            Event newEvent = CreateEvent();

            EventRegistration registration1 = new EventRegistration(
                member1.Id, newEvent.ID, DateTime.Now);

            EventRegistration registration2 = new EventRegistration(
                member2.Id, newEvent.ID, DateTime.Now);

            // Act
            repository.Add(registration1);
            repository.Add(registration2);

            // Assert
            Assert.AreEqual(2, repository.GetAll().Count);
        }

        [TestMethod]
        public void TestGetByEventId()
        {
            // Arrange
            Member member = CreateMember();
            Event newEvent = CreateEvent();

            EventRegistration registration = new EventRegistration(
                member.Id, newEvent.ID, DateTime.Now);

            repository.Add(registration);

            // Act
            var result = repository.GetByEventId(newEvent.ID);

            // Assert
            Assert.AreEqual(1, result.Count);
        }

        [TestMethod]
        public void TestGetByMemberId()
        {
            // Arrange
            Member member = CreateMember();
            Event newEvent = CreateEvent();

            EventRegistration registration = new EventRegistration(
                member.Id, newEvent.ID, DateTime.Now);

            repository.Add(registration);

            // Act
            var result = repository.GetByMemberId(member.Id);

            // Assert
            Assert.AreEqual(1, result.Count);
        }

        [TestMethod]
        public void TestRegistrationAlreadyExists()
        {
            // Arrange
            Member member = CreateMember();
            Event newEvent = CreateEvent();

            EventRegistration registration1 = new EventRegistration(
                member.Id, newEvent.ID, DateTime.Now);

            EventRegistration registration2 = new EventRegistration(
                member.Id, newEvent.ID, DateTime.Now);

            repository.Add(registration1);

            // Act and Assert
            Assert.ThrowsExactly<EventRegistrationAlreadyExistsException>(
                () => repository.Add(registration2));
        }

        [TestMethod]
        public void TestEventFullyBooked()
        {
            // Arrange
            Member member1 = CreateMember();
            Member member2 = CreateMember();

            Event newEvent = new Event(
                "Sailing Day",
                "Sailing Competition",
                DateTime.Now,
                "Holbaek",
                1,
                "Planned",
                true);

            eventRepository.Add(newEvent);

            EventRegistration registration1 = new EventRegistration(
                member1.Id, newEvent.ID, DateTime.Now);

            EventRegistration registration2 = new EventRegistration(
                member2.Id, newEvent.ID, DateTime.Now);

            repository.Add(registration1);

            // Act and Assert
            Assert.ThrowsExactly<EventFullyBookedException>(
                () => repository.Add(registration2));
        }
        [TestMethod]
        public void TestEventNotAvailable()
        {
            Member member = CreateMember();

            Event newEvent = new Event(
                "Closed Event",
                "This event is not available",
                DateTime.Now,
                "Holbaek",
                20,
                "Planned",
                false);

            eventRepository.Add(newEvent);

            EventRegistration registration = new EventRegistration(
                member.Id, newEvent.ID, DateTime.Now);

            Assert.ThrowsExactly<EventNotAvailableException>(
                () => repository.Add(registration));
        }
    }
}
    


