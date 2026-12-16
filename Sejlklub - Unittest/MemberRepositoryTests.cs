using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Projekt___Console.Models;
using Projekt___Console.Repositories;
using Projekt___Console.Exceptions;

namespace Sejlklub___Unittest
{
    [TestClass]
    public class MemberRepositoryTests
    {
        [TestMethod]
        public void AddMemberTest()
        {
            MemberRepository repository = new MemberRepository();
            Member member = new Member("Deniz", "Deniz@zealand.dk", "40004000");

            repository.Add(member);

            Assert.HasCount (1, repository.GetAll());
     
        }
        [TestMethod]
        public void GetAllMembersTest()
        {
            
            MemberRepository repository = new MemberRepository();

            Member member1 = new Member("Deniz", "deniz@zealand.dk", "40004000");
            Member member2 = new Member("Emre", "emre@zealand.dk", "50005000");

            repository.Add(member1);
            repository.Add(member2);

            List<Member> members = repository.GetAll();

            Assert.HasCount(2, members);
            CollectionAssert.Contains(members, member1);
            CollectionAssert.Contains(members, member2);
        }
        [TestMethod]
        public void GetByIdTest()
        {
            MemberRepository repository = new MemberRepository();

            Member member = new Member("Deniz", "deniz@zealand.dk", "40004000");

            repository.Add(member);

            Member? result = repository.GetById(member.Id);

            Assert.IsNotNull(result);
            Assert.AreEqual(member.Id, result.Id);
            Assert.AreEqual(member.Name, result.Name);
        }
        [TestMethod]
        public void RemoveMemberTest()
        {
            MemberRepository repository = new MemberRepository();

            Member member = new Member("Deniz", "deniz@zealand.dk", "40004000");
            repository.Add(member);

            repository.Remove(member.Id);

            Assert.HasCount(0, repository.GetAll());
            Assert.IsNull(repository.GetById(member.Id));
        }
        [TestMethod]
        public void UpdateMemberTest()
        {
            MemberRepository repository = new MemberRepository();

            Member member = new Member("Deniz", "deniz@zealand.dk", "40004000");
            repository.Add(member);
            repository.Update(member.Id, "Deniz Dogru", "DenizDogru@zealand.dk", "50005000");

            Member? result = repository.GetById(member.Id);
            Assert.IsNotNull(result);
            Assert.AreEqual("Deniz Dogru", result.Name);
            Assert.AreEqual("DenizDogru@zealand.dk", result.Email);
            Assert.AreEqual("50005000", result.Phone);
        }
        [TestMethod]
        public void SearchMemberTest()
        {
            MemberRepository repository = new MemberRepository();

            Member member1 = new Member("Deniz", "deniz@zealand.dk", "40004000");
            Member member2 = new Member("Emre", "emre@zealand.dk", "50005000");
            repository.Add(member1);
            repository.Add(member2);

            List<Member> results = repository.Search("den");

            Assert.HasCount(1, results);
            Assert.AreEqual("Deniz", results[0].Name);

        }
        [TestMethod]
        public void MemberAlreadyExistsExceptionTest()
        {
            MemberRepository repository = new MemberRepository();

            Member member = new Member("Deniz", "deniz@zealand.dk", "40004000");

            repository.Add(member);

            Assert.ThrowsExactly<MemberAlreadyExistsException>(
                () => repository.Add(member));
        }

        [TestMethod]
        public void MemberNotFoundExceptionTest()
        {
            MemberRepository repository = new MemberRepository();

            Assert.ThrowsExactly<MemberNotFoundException>(
                () => repository.Remove(999));
        }
    }
}
