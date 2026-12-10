using Projekt___Console.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Projekt___Console.Interfaces;
namespace Projekt___Console.Repositories

{
    public class MemberRepository : IMemberRepository
    {
        private List<Member> _members = new List<Member>();

        public void Add(Member member)
        {
            _members.Add(member);
        }

        public List <Member> GetAll()
        {
            return new List<Member>(_members);
        }

        public Member? GetById(int id)
        {
            foreach (Member member in _members)
            {
                if (member.Id == id)
                {
                    return member;
                }


            }
            return null;
        }
            public void Remove(int id)
        {
            Member? member = GetById(id);

            if (member != null)
            {
                _members.Remove(member);
            }

        }

        public void Update(int id, string name, string email, int phone)
        {
            Member? member = GetById(id);

            if (member != null)
            {
                member.UpdateInfo(name, email, phone);
            }
        }
        public List<Member> Search(string name)
        {
            List<Member> results = new List<Member>();

            foreach (Member member in _members)
            {
                if (member.Name.ToLower().Contains(name.ToLower()))
                {
                    results.Add(member);
                }
            }

            return results;
        }

    }

}
