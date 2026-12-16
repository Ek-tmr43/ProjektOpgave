using Projekt___Console.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Projekt___Console.Interfaces
{
    public interface IBoatRepository
    {
        void Add(Boat boat);
        void Remove(int id);
        List<Boat> GetAll();
        Boat GetByID(int id);
        List<Boat> GetBoatsNeedingMaintenance();
        List<Boat> GetBoatsByType(string type);
        List<Boat> GetBoatsByModel(string model);
        List<Boat> GetBoatsByEngine(bool hasEngine);
        List<Boat> GetBoatsWithMinCapacity(int capacity);
    }
}
