using Projekt___Console.Exceptions;
using Projekt___Console.Models;
using Projekt___Console.Repositories;

//Oprettelse af repositories
BoatRepository boatRepo = new BoatRepository();
MemberRepository memberRepo = new MemberRepository();
EventRepository eventRepo = new EventRepository();
BoatBookingRepository boatBookingRepo = new BoatBookingRepository();
BoatMaintenanceRepository boatMaintenanceRepo = new BoatMaintenanceRepository();

//Oprettelse af Boats
Boat boat = new Boat("EK", "SailBoat", "EK432", 2020, false, 8.2, 2);
Boat boat2 = new Boat("DD", "MotorBoat", "DD32", 2020, true, 6.2, 3);
Boat boat3 = new Boat("EK47", "MotorBoat", "EK472026", 2024, true, 8, 4);
Boat boat4 = new Boat("DD435", "SailBoat", "DD23", 2023, false, 9, 5);

//Tilføjelse af Boats til Repository
try
{
    boatRepo.Add(boat);
    boatRepo.Add(boat2);
    boatRepo.Add(boat3);
    boatRepo.Add(boat4);
}
catch(BoatAlreadyExistsException ex)
{
    Console.WriteLine(ex.Message);
}

//Oprettelse af BoatMaintenane
BoatMaintenance bm1 = new BoatMaintenance(boat, "Needs a new sail", new DateTime(2026, 12, 16));

//Tilføjelse af BoatMaintenance til Repository
boatMaintenanceRepo.Add(bm1);


//Oprettelse af Members
Member member1 = new Member("Lars Bo", "Larsbo@gmail.com", "+45 42506723");

//Tilføjelse af Members til Reposiory

//Oprettelse af Events
Event event1 = new Event("MotorBoat party", "Mød op med din motorbåd og lad os hygge", new DateTime(2026, 12, 26, 15, 00, 00),"Hillerrød SailClub", 100, "..", true);

//Tilføjelse af Events til Repository
eventRepo.Add(event1);

//Oprettelse af Bookings'


//Tilføjelse af Bookigns til BookingsRepository


