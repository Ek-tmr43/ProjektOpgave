using Projekt___Console.Exceptions;
using Projekt___Console.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Projekt___Console.Repositories
{
    public class BoatMaintenanceRepository
    {
        private Dictionary<int, BoatMaintenance> _boatMaintenance = new Dictionary<int, BoatMaintenance>();

        public void Add(BoatMaintenance boatMaintenance)
        {
            foreach(BoatMaintenance bm in _boatMaintenance.Values)
            {
                if (bm.ID == boatMaintenance.ID)
                    throw new BoatMaintenanceAlreadyExistsException("This Boat maintenance has already been added");
            }
            _boatMaintenance.Add(boatMaintenance.ID, boatMaintenance);
        }

        public void Remove(int id)
        {
            _boatMaintenance.Remove(id);
        }

        public void Print()
        {
            foreach(BoatMaintenance bm in _boatMaintenance.Values)
            {
                Console.WriteLine(bm);
            }
        }

        public void SpecificBoat(Boat boat)
        {
            bool foundMaintenanceInfo = false;

          foreach(BoatMaintenance bm in _boatMaintenance.Values)
            {
                if (bm.Boat == boat)
                {
                    Console.WriteLine(bm);
                    foundMaintenanceInfo = true;
                }
            }

          if(foundMaintenanceInfo==false)
                Console.WriteLine("This boat does not have any saved maintenance");
        }
        public void SpecificBoatByID(int id)
        {
            bool foundMaintenanceInfo = false;

            foreach (BoatMaintenance bm in _boatMaintenance.Values)
            {
                if (bm.ID == id)
                {
                    Console.WriteLine(bm);
                    foundMaintenanceInfo = true;
                }
            }

            if (foundMaintenanceInfo == false)
                Console.WriteLine("This boat does not have any saved maintenance");
        }
    }

}
