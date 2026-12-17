using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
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

        //oprettet konstruktør med 7 parametre for at angive alle booking oplysninger til et nyt objekt.//
        // Benytte "&&" da både  "IsAvailable", og "Checkdate" skal være gyldige før resultatet kan være "true".//
        public BoatBooking( string name, int memberId, int boatId, DateTime startDate, DateTime endDate,
            string status, bool isAvailable)
        {
            
            Name = name;
            MemberId = memberId;
            BoatId = boatId;
            StartDate = startDate;
            EndDate = endDate;
            Status = status;
            IsAvailable = isAvailable && CheckDate();
        }

          

        // Oprette CheckDate() metode for at valdiere Bookingperiode//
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

        // Oprette Confirm() metode for at bekræfter hvis betngelserne er opfyld//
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