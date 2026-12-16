using Projekt___Console.Exceptions;
using Projekt___Console.Interfaces;
using Projekt___Console.Models;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Text;

namespace Projekt___Console.Repositories
{
    public class BoatRepository:IBoatRepository
    {
        private Dictionary<int, Boat> _boats = new Dictionary<int, Boat>();
        private int _nextID = 1;

        public void Add(Boat boat)
        {
            if (_boats.ContainsKey(boat.ID))
            {
                throw new BoatAlreadyExistsException("This Boat already exists");
            }
            boat.ID = _nextID++;
            _boats.Add(boat.ID, boat);
        }

        public void Remove(int id)
        {
            if (!_boats.ContainsKey(id))
            {
                throw new BoatNotFoundException("Boat is not found and does not exist");
            }
            _boats.Remove(id);
        }

        public List<Boat> GetAll()
        {
            return new List<Boat>(_boats.Values);
        }

        public Boat GetByID(int id)
        {
            if (!_boats.ContainsKey(id))
            {
                throw new BoatNotFoundException("Boat is not found or doesnt exist");
            }
            return _boats[id];
        }

       public List<Boat> GetBoatsNeedingMaintenance()
        {
            List<Boat> BoatsNeedsMaintenance = new List<Boat>();

            foreach(Boat b in _boats.Values)
            {
                if (b.NeedsMaintenance == true)
                {
                    BoatsNeedsMaintenance.Add(b);
                }
            }
            return BoatsNeedsMaintenance;
        }

        public List<Boat> GetBoatsByType(string type)
        {
            List<Boat> BoatsByType = new List<Boat>();
            foreach(Boat b in _boats.Values)
            {
                if (b.Type == type)
                {
                    BoatsByType.Add(b);
                }
            }
            return BoatsByType;
        }

        public List<Boat> GetBoatsByModel(string model)
        {
            List<Boat> BoatsByModel = new List<Boat>();
            foreach(Boat b in _boats.Values)
            {
                if (b.Model == model)
                {
                    BoatsByModel.Add(b);
                }
            }
            return BoatsByModel;
        }

        public List<Boat> GetBoatsByEngine(bool hasEngine)
        {
            List<Boat> BoatsByEngine = new List<Boat>();
            foreach(Boat b in _boats.Values)
            {
                if (b.Engine == hasEngine)
                {
                    BoatsByEngine.Add(b);
                }
            }
            return BoatsByEngine;
        }

        public List<Boat> GetBoatsWithMinCapacity(int capacity)
        {
            List<Boat> BoatsByMinCapacity = new List<Boat>();
            foreach(Boat b in _boats.Values)
            {
                if (b.Capacity >= capacity)
                {
                    BoatsByMinCapacity.Add(b);
                }
            }
            return BoatsByMinCapacity;
        }

        
    }
}
