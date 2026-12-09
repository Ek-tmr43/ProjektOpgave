using Projekt___Console.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Projekt___Console.Repositories
{
     public class BoatBookingRepository
    {

        public List<BoatBooking> _bookings;
        private int _nextId;


        
        public BoatBookingRepository()
        {
            _bookings = new List<BoatBooking>();
            _nextId = 1;
        }

        
        public BoatBooking Add(BoatBooking booking)
        {
            if (!CheckAvailability(booking.BoatId,
                booking.StartDate, booking.EndDate))
            {
                throw new InvalidOperationException(
                    "The boat is not available");
            }

            booking.ID = _nextId++;
            booking.Confirm();

            _bookings.Add(booking);

            return booking;
        }

        
        public List<BoatBooking> GetAll()
        {
            return new List<BoatBooking>(_bookings);
        }

        
        public BoatBooking? GetById(int id)
        {
            return _bookings.Find(b => b.ID == id);
        }

        
        public List<BoatBooking> SearchByName(string name)
        {
            return _bookings.Where(b =>
                b.Name.Contains(name,
                StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        
        public List<BoatBooking> GetByMemberId(int memberId)
        {
            return _bookings.Where(b =>
                b.MemberId == memberId).ToList();
        }

        
        public BoatBooking? Update(int id,
            BoatBooking booking)
        {
            BoatBooking? existing = GetById(id);

            if (existing == null)
            {
                return null;
            }

            if (!CheckAvailability(booking.BoatId,
                booking.StartDate, booking.EndDate, id))
            {
                throw new InvalidOperationException(
                    "The boat is not available");
            }

            existing.Name = booking.Name;
            existing.StartDate = booking.StartDate;
            existing.EndDate = booking.EndDate;
            existing.MemberId = booking.MemberId;
            existing.BoatId = booking.BoatId;

            return existing;
        }

    
        public BoatBooking? Delete(int id)
        {
            BoatBooking? booking = GetById(id);

            if (booking != null)
            {
                _bookings.Remove(booking);
            }

            return booking;
        }

        
        public void CancelBooking(int id)
        {
            BoatBooking? booking = GetById(id);

            if (booking != null)
            {
                booking.Cancel();
            }
        }

        public bool CheckAvailability(int boatId,
            DateTime startDate, DateTime endDate,
            int? excludeId = null)
        {
            if (endDate <= startDate)
            {
                throw new ArgumentException(
                    "Invalid booking period");
            }

            return !_bookings.Any(b =>
                b.BoatId == boatId &&
                b.ID != excludeId &&
                b.Status != "Cancelled" &&
                startDate < b.EndDate &&
                endDate > b.StartDate);
        }
    }
}