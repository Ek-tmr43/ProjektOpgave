using Projekt___Console.Models;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Projekt___Console.Repositories
{
    public class BoatMaintenanceRepository
    {
        private Dictionary<int, BoatMaintenance> _boatMaintenance = new Dictionary<int, BoatMaintenance>();

        public void Add(BoatMaintenance boatMaintenance)
        {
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
    }
}
