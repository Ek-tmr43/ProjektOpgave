using System;
using System.Collections.Generic;
using System.Text;

namespace Projekt___Console.Models
{
    public class BoatMaintenance
    {
        private static int _nextID = 1;
        public int ID { get; private set; }
        public Boat Boat { get;  set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsCompleted { get; private set; }

        public BoatMaintenance(Boat boat, string description, DateTime startDate)
        {
            Boat = boat;
            Description = description;
            StartDate = startDate;
            EndDate = null;
            ID = _nextID++;
            IsCompleted = false;
            Boat.NeedsMaintenance = true;
        }

        public void Completed()
        {
            IsCompleted = true;
            EndDate = DateTime.Now;
            Boat.NeedsMaintenance = false;
        }

        
        public override string ToString()
        {
            return $"----- Boat Maintenance ID: {ID} ------\n" +
                $"Which boat:\n{Boat}\n" +
                $"Description: {Description}\n\n" +
                $"Start Date: {StartDate}\n" +
                $"End Date: {EndDate}\n\n" +
                $"Is Fixed: {IsCompleted}\n\n" +
                $"-----------------------------------";
        }
    }
}
