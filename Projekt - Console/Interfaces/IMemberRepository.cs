using Projekt___Console.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Projekt___Console.Interfaces
{
    public interface IMemberRepository
    {
        void Add(Member member);
        void Remove(int id);
        void Update(int id, string name, string email, string phone);
        Member? GetById(int id);
        List<Member> GetAll();
        List<Member> Search(string name);
    }
}
