using Projekt___Console.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Projekt___Console.Interfaces;
using Projekt___Console.Exceptions;
namespace Projekt___Console.Repositories

{
    public class MemberRepository : IMemberRepository
    {
        private Dictionary <int, Member> _members = new Dictionary <int, Member>();

        private int _nextID = 1;

        public void Add(Member member)
        {
            if (member.Id!=0)
            {
                throw new MemberAlreadyExistsException("Member already exists");
            }

            member.Id = _nextID++;
            _members.Add(member.Id, member);
        }

        public List <Member> GetAll()
        {
            return new List<Member>(_members.Values);
        }

        public Member? GetById(int id)
        {
            if (_members.ContainsKey(id))
            {
                return _members[id];
            }

            return null;
        }

        public void Remove(int id)
        {
            Member? member = GetById(id);

                if (member == null)
                {
                    throw new MemberNotFoundException("Member not found");
                }

            _members.Remove(id);
        }

        

        public void Update(int id, string name, string email, string phone)
        {
            Member? member = GetById(id);

            if (member == null)
            {
                throw new MemberNotFoundException("Member not found");
            }

            member.UpdateInfo(name, email, phone);
            }
        
        public List<Member> Search(string name)
        {
            List<Member> results = new List<Member>();

            foreach (Member member in _members.Values)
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
