using Projekt___Console.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Projekt___Console.Interfaces
{
    public interface IBoatRepository
    {
        void Add(Boat boat);
        void Remove(int id);
        List<Boat> GetAll();
    }
}
