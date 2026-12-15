using Projekt___Console.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Projekt___Console.Interfaces
{
    public interface IBoatMaintenanceRepository
    {
        void Add(BoatMaintenance boatMaintenance);
        void Remove(int id);
        List<BoatMaintenance> GetAll();
        List<BoatMaintenance> GetByBoat(Boat boat);
        List<BoatMaintenance> GetByBoatID(int id);
  
    }
}
