using Projekt___Console.Exceptions;
using Projekt___Console.Interfaces;
using Projekt___Console.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Projekt___Console.Repositories
{
    public class BoatMaintenanceRepository : IBoatMaintenanceRepository
    {
        private Dictionary<int, BoatMaintenance> _boatMaintenance = new Dictionary<int, BoatMaintenance>();
        private int _nextID = 1;
        public void Add(BoatMaintenance boatMaintenance)
        {
            if (_boatMaintenance.ContainsKey(boatMaintenance.ID))
            {
                throw new BoatMaintenanceAlreadyExistsException("This Boat maintenance has already been added");
            }
            boatMaintenance.ID = _nextID++;
            _boatMaintenance.Add(boatMaintenance.ID, boatMaintenance);
        }

        public void Remove(int id)
        {
            if (!_boatMaintenance.ContainsKey(id))
            {
                throw new BoatMaintenanceNotFoundException("Boat Maintenance is not found and does not exist");
            }
            _boatMaintenance.Remove(id);
        }

        public List<BoatMaintenance> GetAll()
        {
            return new List<BoatMaintenance>(_boatMaintenance.Values);
        }


        public List<BoatMaintenance> GetByBoat(Boat boat)
        {
            List<BoatMaintenance> SpecificBoatMaintenance = new List<BoatMaintenance>();

            foreach (BoatMaintenance bm in _boatMaintenance.Values)
            {
                if (bm.Boat == boat)
                {
                    SpecificBoatMaintenance.Add(bm);
                }   
            }
            return SpecificBoatMaintenance;
        }
       public List<BoatMaintenance> GetByBoatID(int id)
        {
            List<BoatMaintenance> SpecifikBoatIDMaintenance = new List<BoatMaintenance>();
            foreach(BoatMaintenance bm in _boatMaintenance.Values)
            {
                if (bm.ID == id)
                {
                    SpecifikBoatIDMaintenance.Add(bm);
                }
            }
            return SpecifikBoatIDMaintenance;
        }
       
    }

}
