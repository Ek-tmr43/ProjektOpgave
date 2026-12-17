using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Text;

namespace Projekt___Console.Models
{

    public class BoatBooking
    {
        
        public int ID { get; set; }
        public string Name { get; set; }
        public Member Member { get; set; }
        public Boat Boat { get; set; }
        public DateTime StartDate { get; set;}
        public DateTime EndDate { get; set; }
        public string Status { get; set; }
        public bool IsAvailable { get; set; } = true;

        //oprettet konstruktør med 8 parametre for at angive alle booking oplysninger til et nyt objekt.//
        // Benytte "&&" da både  "IsAvailable", og "Checkdate" skal være gyldige før resultatet kan være "true".//
        public BoatBooking(Member member, Boat boat, DateTime startDate, DateTime endDate,
             bool isAvailable)
        {
            Member = member;
            Boat = boat;
            StartDate = startDate;
            EndDate = endDate;
            Status = "Pending";
            IsAvailable = isAvailable && CheckDate();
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
                   $"Name: {Member.Name}, " +
                   $"Member ID: {Member.Id}, " +
                   $"Boat ID: {Boat.ID}, " +
                   $"StartDate: {StartDate:dd-MM-yyyy}, " +
                   $"EndDate: {EndDate:dd-MM-yyyy}, " +
                   $"Status: {Status}, " +
                   $"IsAvailable: {IsAvailable}";
        }
    }
}