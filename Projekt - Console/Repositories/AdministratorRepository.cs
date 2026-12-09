using Projekt___Console.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Projekt___Console.Repositories
{
  
    public class AdministratorRepository
    {
       
        public List<Admin> _administrator;
        public int _nextId;

       
        public AdministratorRepository()
        {
            _administrator = new List<Admin>();
            _nextId = 1;
        }

      
        public Admin Add(Admin administrator)
        {
            administrator.ID = _nextId++;
            _administrator.Add(administrator);

            return administrator;
        }

       
        public List<Admin> GetAll()
        {
            return new List<Admin>(_administrator);
        }

       
        public Admin GetById(int id)
        {
            return _administrator.Find(a => a.ID == id);
        }

        
        public List<Admin> SearchByName(string name)
        {
            return _administrator.Where(a =>
                a.Name.Contains(name,
                StringComparison.OrdinalIgnoreCase)).ToList();
        }

       
        public Admin Update(
            int id, Admin administrator)
        {
            Admin existing = GetById(id);

            if (existing != null)
            {
                existing.Name = administrator.Name;
                existing.Phone = administrator.Phone;
                existing.Email = administrator.Email;
            }

            return existing;
        }

     
        public Admin Delete(int id)
        {
            Admin administrator = GetById(id);

            if (administrator != null)
            {
                _administrator.Remove(administrator);
            }

            return administrator;
        }
    }
}