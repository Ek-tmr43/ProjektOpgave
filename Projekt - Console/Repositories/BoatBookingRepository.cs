using Projekt___Console.Interfaces;
using Projekt___Console.Models;
using System;

using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Projekt___Console.Repositories
{
     public class BoatBookingRepository:IBookingRepository
    {
   
            public List<BoatBooking> _bookings;
        public int _nextId;

            public BoatBookingRepository()
            {
                _bookings = new List<BoatBooking>();
                _nextId = 1;
            }

           
            public BoatBooking Add(BoatBooking booking)
            {
                booking.IsAvailable = CheckAvailability(
                    booking.Boat.ID,
                    booking.StartDate,
                    booking.EndDate);

                if (!booking.IsAvailable)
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

            
            public BoatBooking? Update(int id, BoatBooking booking)
            {
                BoatBooking? existingBooking = GetById(id);

                if (existingBooking == null)
                {
                    return null;
                }

                if (!CheckAvailability(
                    booking.Boat.ID,
                    booking.StartDate,
                    booking.EndDate,
                    id))
                {
                    throw new InvalidOperationException(
                        "The boat is not available");
                }

                existingBooking.Name = booking.Name;
                existingBooking.Member.Id = booking.Member.Id;
                existingBooking.Boat.ID = booking.Boat.ID;
                existingBooking.StartDate = booking.StartDate;
                existingBooking.EndDate = booking.EndDate;
                existingBooking.IsAvailable = true;

                return existingBooking;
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

           
            public bool CheckAvailability(
                int boatId,
                DateTime startDate,
                DateTime endDate,
                int? excludeId = null)
            {
                if (endDate <= startDate)
                {
                    throw new ArgumentException(
                        "Invalid booking period");
                }

            return !_bookings.Any(b =>
                b.Boat.ID == boatId &&
                b.ID != excludeId &&
                b.Status != "Cancelled" &&
                startDate < b.EndDate &&
                endDate > b.StartDate);
            }
        }
    }