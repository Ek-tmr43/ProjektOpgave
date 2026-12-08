using System;
using System.Collections.Generic;
using System.Text;

namespace Projekt___Console.Models
{
    public class Boat
    {
        private static int _nextID = 1;
        public int ID { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Model { get; set; }
        public int BuildYear { get; set; }
        public bool Engine { get; set; }
        public double Size { get; set; }
        public int Capacity { get; set; }
        public bool NeedsMaintenance { get; set; }

        public Boat(string name, string type, string model, int buildYear, bool engine, double size, int capacity,bool needsMaintanance)
        {
            Name = name;
            Type = type;
            Model = model;
            BuildYear = buildYear;
            Engine = true;
            Size = size;
            Capacity = capacity;
            NeedsMaintenance = false;
            ID = _nextID++;
        }

        public override string ToString()
        {
            return $"Boat ID: {ID}\n" +
                $"Name: {Name}\n" +
                $"Model: {Model}\n" +
                $"Build Year: {BuildYear}\n" +
                $"Has engine: {Engine}\n" +
                $"Size: {Size}\n" +
                $"Capacity: {Capacity}\n" +
                $"Needs Maintanance: {NeedsMaintenance}\n";
                
        }
        

    }
}
