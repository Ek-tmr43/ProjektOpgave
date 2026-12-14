using Projekt___Console.Exceptions;
using Projekt___Console.Models;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Text;

namespace Projekt___Console.Repositories
{
    public class BoatRepository
    {
        private Dictionary<int, Boat> _boat = new Dictionary<int, Boat>();

        public void Add(Boat boat)
        {
            foreach (Boat b in _boat.Values)
                if (b.ID == boat.ID)
                    throw new BoatAlreadyExistsException("This boat has already been added");
            _boat.Add(boat.ID, boat);
        }

        public void Remove(int id)
        {
            _boat.Remove(id);
        }

        public void Print()
        {
            foreach(Boat b in _boat.Values)
            {
                Console.WriteLine(b);
            }
        }

        


    }
}
