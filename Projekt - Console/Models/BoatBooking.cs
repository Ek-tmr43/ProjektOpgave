using System;
using System.Collections.Generic;
using System.Text;

namespace Projekt___Console.Models
{

    public class BoatBooking
    {
        //properties
        public int ID { get; set; }
        public string Name { get; set; }
        public int MemberId { get; set; }
        public int BoatId { get; set; }
        public DateTime StartDate { get; set;}
        public DateTime EndDate { get; set; }
        public string Status { get; set; }
        public bool IsAvailable { get; set; } = true;

        //oprettet konstruktør med 8 parametre for at angive alle booking oplysninger til et nyt objekt.//
        // Benytte "&&" da både  "IsAvailable", og "Checkdate" skal være gyldige før resultatet kan være "true".//
        public BoatBooking(int id, string name, int memberId, int boatId, DateTime startDate, DateTime endDate,
            string status, bool isAvailable)
        {
            ID = id;
            Name = name;
            MemberId = memberId;
            BoatId = boatId;
            StartDate = startDate;
            EndDate = endDate;
            Status = status;
            IsAvailable = isAvailable && CheckDate();
        }

        //Oprettet parameterløs konstruktør for at tildele oplysninger efterfølgende.//
        public BoatBooking()
        {
            Name = "";
            Status = "Pending";
            StartDate = DateTime.Today;
            EndDate = DateTime.Today.AddDays(1);
            IsAvailable = true;
        }

        //oprettet constructor med 6 parameter, som er constructor overloading for at gøre de
        public BoatBooking(int id, string name,
            int memberId, int boatId,
            DateTime startDate, DateTime endDate)
        {
            ID = id;
            Name = name;
            MemberId = memberId;
            BoatId = boatId;
            StartDate = startDate;
            EndDate = endDate;
            Status = "Pending";
            IsAvailable = CheckDate();
        }


        public bool CheckDate()
        {
            if (StartDate.Date < DateTime.Today)
            {
                return false;
            }

            if (EndDate <= StartDate)
            {
                return false;
            }

            return true;
        }


        public void Confirm()
        {
            if (IsAvailable && CheckDate())
            {
                Status = "Confirmed";
            }
            else
            {
                throw new InvalidOperationException(
                    "Booking is not available");
            }
        }


        public void Cancel()
        {
            Status = "Cancelled";
        }


        public override string ToString()
        {
            return $"BoatBookingID: {ID}, " +
                   $"Name: {Name}, " +
                   $"Member ID: {MemberId}, " +
                   $"Boat ID: {BoatId}, " +
                   $"StartDate: {StartDate:dd-MM-yyyy}, " +
                   $"EndDate: {EndDate:dd-MM-yyyy}, " +
                   $"Status: {Status}, " +
                   $"IsAvailable: {IsAvailable}";
        }
    }
}