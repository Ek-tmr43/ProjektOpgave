using System;
using System.Collections.Generic;
using System.Text;

namespace Projekt___Console.Models
{
  
    public class BoatBooking
    {
       
        public int _id;
        public string _name;
        public DateTime _startDate;
        public DateTime _endDate;
        public string _status;
        public int _memberId;
        public int _boatId;

      
        public int ID
        {
            get { return _id; }
            set { _id = value; }
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public DateTime StartDate
        {
            get { return _startDate; }
            set { _startDate = value; }
        }

        public DateTime EndDate
        {
            get { return _endDate; }
            set { _endDate = value; }
        }

        public string Status
        {
            get { return _status; }
            private set { _status = value; }
        }

        public int MemberId
        {
            get { return _memberId; }
            set { _memberId = value; }
        }

        public int BoatId
        {
            get { return _boatId; }
            set { _boatId = value; }
        }

        public BoatBooking()
        {
            _name = "";
            _status = "Pending";
        }

        
        public BoatBooking(int id, string name,
            DateTime startDate, DateTime endDate,
            int memberId, int boatId)
        {
            if (endDate <= startDate)
            {
                throw new ArgumentException(
                    "EndDate must be after StartDate");
            }

            ID = id;
            Name = name;
            StartDate = startDate;
            EndDate = endDate;
            MemberId = memberId;
            BoatId = boatId;
            _status = "Pending";
        }

        
        public void Confirm()
        {
            Status = "Confirmed";
        }

      
        public void Cancel()
        {
            Status = "Cancelled";
        }

   
        public override string ToString()
        {
            return $"ID: {ID}, Name: {Name}, " +
                   $"StartDate: {StartDate}, " +
                   $"EndDate: {EndDate}, " +
                   $"Status: {Status}, " +
                   $"MemberId: {MemberId}, " +
                   $"BoatId: {BoatId}";
        }
    }
}