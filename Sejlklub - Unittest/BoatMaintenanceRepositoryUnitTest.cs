namespace Sejlklub___Unittest;

using Projekt___Console;
using Projekt___Console.Exceptions;
using Projekt___Console.Models;
using Projekt___Console.Repositories;

[TestClass]
public class BoatMaintenanceRepositoryUnitTest
{

    [TestMethod]
    public void TestBoatMaintenanceAlreadyExistsException()
    {
        BoatMaintenanceRepository boatMaintenance = new BoatMaintenanceRepository();
        Boat boat = new Boat("EK", "SailBoat", "EK432", 2020, false, 8.2, 4);
        BoatMaintenance bm = new BoatMaintenance(boat, "Sail needs fixing", new DateTime(2026, 12, 14, 14, 38, 00));
        boatMaintenance.Add(bm);

        Assert.ThrowsExactly<BoatMaintenanceAlreadyExistsException>(() => boatMaintenance.Add(bm));
    }

    [TestMethod]
    public void TestBoatMaintenanceNotFoundException()
    {
        BoatMaintenanceRepository boatMaintenance = new BoatMaintenanceRepository();

        Assert.ThrowsExactly<BoatMaintenanceNotFoundException>(() => boatMaintenance.Remove(2));
    }

    [TestMethod]
    public void TestGetAllMethod()
    {
        BoatMaintenanceRepository boatMaintenance = new BoatMaintenanceRepository();
        Boat boat = new Boat("EK", "SailBoat", "EK432", 2020, false, 8.2, 4);
        BoatMaintenance bm = new BoatMaintenance(boat, "Sail needs fixing", new DateTime(2026, 12, 14, 14, 38, 00));

        boatMaintenance.Add(bm);
        List<BoatMaintenance> boatMaintenanceInRepository = boatMaintenance.GetAll();

        Assert.AreEqual(1, boatMaintenanceInRepository.Count());
        Assert.Contains(bm, boatMaintenanceInRepository);
    }


}
