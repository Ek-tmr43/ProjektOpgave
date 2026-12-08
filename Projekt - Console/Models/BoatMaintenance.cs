using System;
using System.Collections.Generic;
using System.Text;

namespace Projekt___Console.Models
{
    public class BoatMaintenance
    {
        private static int _nextID = 1;
        public Boat Boat { get;  set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }


    }
}
