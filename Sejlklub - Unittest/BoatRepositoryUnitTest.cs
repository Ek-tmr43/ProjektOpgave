namespace Sejlklub___Unittest;
using Projekt___Console;
using Projekt___Console.Exceptions;
using Projekt___Console.Models;
using Projekt___Console.Repositories;
using System.Runtime.InteropServices;

[TestClass]
public class BoatRepositoryUnitTest

{
    private BoatRepository _boats;
    [TestInitialize]
    public void Setup()
    {
        _boats = new BoatRepository();
    }
    [TestMethod]
    public void TestAddAndBoatAlreadyExistsException()
    {
        Boat boat = new Boat("EK", "SailBoat", "EK432", 2020, false, 8.2, 4);
        _boats.Add(boat);

        Assert.HasCount(1, _boats.GetAll());
        Assert.ThrowsExactly<BoatAlreadyExistsException>(() => _boats.Add(boat));

    }

    [TestMethod]
    public void TestRemoveAndBoatNotFoundException()
    {
        Boat boat = new Boat("EK", "SailBoat", "EK432", 2020, false, 8.2, 4);
        Boat boat2 = new Boat("DD", "MotorBoat", "DD32", 2020, true, 6.2, 2);
        _boats.Add(boat);
        _boats.Add(boat2);
        _boats.Remove(boat.ID);

        Assert.HasCount(1, _boats.GetAll());
        Assert.ThrowsExactly<BoatNotFoundException>(() => _boats.Remove(1));
    }

    [TestMethod]
    public void TestGetAllMethod()
    {
        Boat boat = new Boat("EK", "SailBoat", "EK432", 2020, false, 8.2, 4);
        Boat boat2 = new Boat("DD", "MotorBoat", "DD32", 2020, true, 6.2, 2);

        _boats.Add(boat);
        _boats.Add(boat2);
        List<Boat> boatInRepository = _boats.GetAll();

        Assert.AreEqual(2, boatInRepository.Count());
        Assert.Contains(boat, boatInRepository);
        Assert.Contains(boat2, boatInRepository);
    }

    [TestMethod]
    public void TestGetByIDMethodAndException()
    {
        Boat boat = new Boat("EK", "SailBoat", "EK432", 2020, false, 8.2, 4);
        Boat boat2 = new Boat("DD", "MotorBoat", "DD32", 2020, true, 6.2, 2);
        Boat boat3 = new Boat("EK47", "MotorBoat", "EK472026", 2024, true, 8, 4);

        _boats.Add(boat);
        _boats.Add(boat2);
        _boats.Add(boat3);

        Boat boatByID = _boats.GetByID(boat.ID);

        Assert.AreSame(boatByID, boat);
        Assert.ThrowsExactly<BoatNotFoundException>(() => _boats.GetByID(5));
    }

    [TestMethod]
    public void TestGetBoatsNeedingMaintenanceMethod()
    {
        Boat boat = new Boat("EK", "SailBoat", "EK432", 2020, false, 8.2, 4);
        Boat boat2 = new Boat("DD", "MotorBoat", "DD32", 2020, true, 6.2, 2);
        Boat boat3 = new Boat("EK47", "MotorBoat", "EK472026", 2024, true, 8, 4);

        _boats.Add(boat);
        _boats.Add(boat2);
        _boats.Add(boat3);

        boat.NeedsMaintenance = true;
        boat2.NeedsMaintenance = true;

        List<Boat> boatsNeedingMaintenance = _boats.GetBoatsNeedingMaintenance();
        Assert.HasCount(2, boatsNeedingMaintenance);
    }

    [TestMethod]
    public void GetBoatsByTypeMethod()
    {
        Boat boat = new Boat("EK", "SailBoat", "EK432", 2020, false, 8.2, 4);
        Boat boat2 = new Boat("DD", "MotorBoat", "DD32", 2020, true, 6.2, 2);
        Boat boat3 = new Boat("EK47", "MotorBoat", "EK472026", 2024, true, 8, 4);

        _boats.Add(boat);
        _boats.Add(boat2);
        _boats.Add(boat3);

        List<Boat> boatsByType = _boats.GetBoatsByType("MotorBoat");

        Assert.HasCount(2, boatsByType);
    }

}
