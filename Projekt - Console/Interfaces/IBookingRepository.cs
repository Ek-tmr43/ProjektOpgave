using Projekt___Console.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Projekt___Console.Interfaces
{
    public interface IBookingRepository
   
      
        {
            BoatBooking Add(BoatBooking booking);

            List<BoatBooking> GetAll();

            BoatBooking? GetById(int id);

            BoatBooking? Update(int id, BoatBooking booking);

            BoatBooking? Delete(int id);

            void CancelBooking(int id);

            bool CheckAvailability(
                int boatId,
                DateTime startDate,
                DateTime endDate,
                int? excludeId = null);
        }
    }