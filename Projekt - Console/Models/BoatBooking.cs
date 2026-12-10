using System;
using System.Collections.Generic;
using System.Text;

namespace Projekt___Console.Models
{
  
    public class BoatBooking
    {
   
            public int _id;
            public string _name;
            public int _memberId;
            public int _boatId;
            public DateTime _startDate;
            public DateTime _endDate;
            public string _status;
            public bool _isAvailable;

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

            public bool IsAvailable
            {
                get { return _isAvailable; }
                set { _isAvailable = value; }
            }

          
            public BoatBooking()
            {
                _name = "";
                _status = "Pending";
                _isAvailable = false;
            }

           
            public BoatBooking(int id, string name,
                int memberId, int boatId,
                DateTime startDate, DateTime endDate)
            {
                if (endDate <= startDate)
                {
                    throw new ArgumentException(
                        "End date must be after start date");
                }

                _id = id;
                _name = name;
                _memberId = memberId;
                _boatId = boatId;
                _startDate = startDate;
                _endDate = endDate;
                _status = "Pending";
                _isAvailable = false;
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
                       $"Member ID: {MemberId}, Boat ID: {BoatId}, " +
                       $"Start: {StartDate}, End: {EndDate}, " +
                       $"Status: {Status}";
            }
        }
    }