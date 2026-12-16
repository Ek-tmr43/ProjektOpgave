using System;
using System.Collections.Generic;
using System.Text;

namespace Projekt___Console.Models
{
    public class Boat
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Model { get; set; }
        public int BuildYear { get; set; }
        public bool Engine { get; set; }
        public double Size { get; set; }
        public int Capacity { get; set; }
        public bool NeedsMaintenance { get; set; }

        public Boat(string name, string type, string model, int buildYear, bool engine, double size, int capacity)
        {
            Name = name;
            Type = type;
            Model = model;
            BuildYear = buildYear;
            Engine = engine;
            Size = size;
            Capacity = capacity;
            NeedsMaintenance = false;
        }

        public override string ToString()
        {
            return $"Boat ID: {ID}\n" +
                $"Name: {Name}\n" +
                $"Model: {Model}\n" +
                $"Build Year: {BuildYear}\n" +
                $"Has engine: {Engine}\n" +
                $"Size: {Size} meter(s)\n" +
                $"Capacity: {Capacity} people\n" +
                $"Needs Maintanance: {NeedsMaintenance}\n";
        }
    }
}
