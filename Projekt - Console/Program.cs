using Projekt___Console.Models;
using Projekt___Console.Repositories;

//BoatBooking
BoatBookingRepository repository = new BoatBookingRepository();

// Create booking
BoatBooking booking1 = new BoatBooking(
    0,
    "Kim",
    1,
    2,
    DateTime.Today.AddDays(1),
    DateTime.Today.AddDays(5)
);

BoatBooking booking2 = new BoatBooking(
    0,
    "Peter",
    2,
    3,
    DateTime.Today.AddDays(2),
    DateTime.Today.AddDays(6)
);

try
{
    // Add
    repository.Add(booking1);
    repository.Add(booking2);

    // GetAll
    Console.WriteLine("All bookings:");

    foreach (BoatBooking booking in repository.GetAll())
    {
        Console.WriteLine(booking);
    }

    // GetById
    Console.WriteLine("\nFind booking:");

    BoatBooking? foundBooking = repository.GetById(1);

    Console.WriteLine(foundBooking);

    // Update
    BoatBooking updatedBooking = new BoatBooking(
        1,
        "Kim Hansen",
        1,
        2,
        DateTime.Today.AddDays(3),
        DateTime.Today.AddDays(7)
    );

    repository.Update(1, updatedBooking);

    Console.WriteLine("\nUpdated booking:");
    Console.WriteLine(repository.GetById(1));

    // CheckAvailability
    bool available = repository.CheckAvailability(
        2,
        DateTime.Today.AddDays(4),
        DateTime.Today.AddDays(6)
    );

    Console.WriteLine("\nBoat available: " + available);

    // Cancel
    repository.CancelBooking(1);

    Console.WriteLine("\nCancelled booking:");
    Console.WriteLine(repository.GetById(1));

    // Delete
    repository.Delete(2);

    // Show remaining bookings
    Console.WriteLine("\nRemaining bookings:");

    foreach (BoatBooking booking in repository.GetAll())
    {
        Console.WriteLine(booking);
    }
}
catch (Exception ex)
{
    Console.WriteLine("Error: " + ex.Message);
}
