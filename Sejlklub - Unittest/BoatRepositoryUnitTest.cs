namespace Sejlklub___Unittest;
using Projekt___Console;
using Projekt___Console.Exceptions;
using Projekt___Console.Models;
using Projekt___Console.Repositories;

[TestClass]
public class BoatRepositoryUnitTest

{
    [TestMethod]
    public void TestAddAndException()
    {
        BoatRepository boats = new BoatRepository();
        Boat boat = new Boat("EK", "SailBoat", "EK432", 2020, false, 8.2, 4);
        boats.Add(boat);
        List<Boat> boatsInRepository = boats.GetAll();

        Assert.AreEqual(1, boatsInRepository.Count);
        Assert.ThrowsExactly<BoatAlreadyExistsException>(() => boats.Add(boat));
        
    }

    [TestMethod]
    public void TestBoatNotFoundException()
    {
        BoatRepository boats = new BoatRepository();
        Assert.ThrowsExactly<BoatNotFoundException>(() => boats.Remove(2));
    }

    [TestMethod]
    public void TestGetAllMethod()
    {
        BoatRepository boats = new BoatRepository();
        Boat boat = new Boat("EK", "SailBoat", "EK432", 2020, false, 8.2, 4);
        Boat boat2 = new Boat("DD", "MotorBoat", "DD32", 2020, true, 6.2, 2);

        boats.Add(boat);
        boats.Add(boat2);
        List<Boat> boatInRepository = boats.GetAll();

        Assert.AreEqual(2, boatInRepository.Count());
        Assert.Contains(boat, boatInRepository);
        Assert.Contains(boat2, boatInRepository);
    }
}
