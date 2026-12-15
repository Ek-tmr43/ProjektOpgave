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

        public void Add(Boat boat)
        {
            if (_boats.ContainsKey(boat.ID))
            {
                throw new BoatAlreadyExistsException("This Boat already exists");
            }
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

        public List<Boat> GetByType(string type)
        {
            List<Boat> BoatByType = new List<Boat>();
            foreach(Boat b in _boats.Values)
            {
                if (b.Type == type)
                {
                    BoatByType.Add(b);
                }
            }
            return BoatByType;
        }

        
    }
}
