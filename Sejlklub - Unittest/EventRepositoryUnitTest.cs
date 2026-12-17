using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Projekt___Console.Models;
using Projekt___Console.Repositories;

namespace Sejlklub___Unittest
{
    [TestClass]
    public class EventRepositoryUnitTest
    {
        [TestMethod]
        public void TestAddEvent()
        {
            // Arrange
            EventRepository repository = new EventRepository();

                Event newEvent = new Event(
                "Summer Party",
                "Summer Event",
                DateTime.Now,
                "Holbæk",
                20,
                "Planned",
                true);
            // Act
            repository.Add(newEvent);

            //Assert 
            Assert.AreEqual(1, repository.GetAll().Count);
                
        }
        [TestMethod]
        public void TestRemoveEvent()
            {
            //Arrange
            EventRepository repository = new EventRepository();

            Event newEvent = new Event(
                "Summer Party",
                "Summer Event",
                DateTime.Now,
                "Holbæk",
                20,
                "Planned",
                true);

            repository.Add(newEvent);

            //Act
            repository.Remove(newEvent.ID);

            //Assert
            Assert.AreEqual(0, repository.GetAll().Count);
            }
        [TestMethod]
        public void TestGetById()
        {
            // Arrange
            EventRepository repository = new EventRepository();

            Event newEvent = new Event(
                "Summer Party",
                "Summer Event",
                DateTime.Now,
                "Holbæk",
                20,
                "Planned",
                true);

            repository.Add(newEvent);

            //Act

            Event? result = repository.GetById(newEvent.ID);

            //Assert

            Assert.IsNotNull(result);
            Assert.AreEqual("Summer Party", result.Name);
        }

        [TestMethod]
        public void TestGetAll()
        {
            //Arrange
            EventRepository repository = new EventRepository();

            Event event1 = new Event(
                "Summer Party", "Summer Event", DateTime.Now, "Holbæk", 20, "Planned", true);

            Event event2 = new Event(
                "Sailing Day", "Sailing Competion", DateTime.Now, "Holbæk" ,15, "Planned", true);


            //Act
            repository.Add(event1);
            repository.Add(event2);

            //Assert
            Assert.AreEqual(2, repository.GetAll().Count);

        }
        [TestMethod]
        public void TestSearch()
        {
            // Arrange 
            EventRepository repository = new EventRepository();

            Event newEvent = new Event(
                "Summer Party", "Summer Event", DateTime.Now, "Holbæk", 20, "Planned", true);

            repository.Add(newEvent);

            //Act
            var result = repository.Search("Summer Party");

            //Assert
            Assert.AreEqual(1, result.Count);

        }
        [TestMethod]
        public void TestUpdateEvent()
        {
            //Arrange
            EventRepository repository = new EventRepository();

            Event newEvent = new Event(
                "Summer Party",
                "Summer Event",
                DateTime.Now,
                "Holbæk",
                20,
                "Planned",
                true
                );

            repository.Add(newEvent);

            //Act

            repository.Update(
                newEvent.ID,
                "Sailing Day",
                "Sailing Competion",
                DateTime.Now,
                "Holbæk",
                30,
                "Ongoing",
                true);

            //Assert
            Event? result = repository.GetById(newEvent.ID);

            Assert.IsNotNull(result);
            Assert.AreEqual("Sailing Day", result.Name);
            Assert.AreEqual(30, result.MaxParticipants);
            Assert.AreEqual("Ongoing", result.Status);
            
           

        }
    }

}