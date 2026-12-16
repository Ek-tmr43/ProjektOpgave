namespace Sejlklub___Unittest;

using Projekt___Console.Models;
using System;
using System.Collections.Generic;
using System.Text;


[TestClass]
public class BoatBookingReporsitooryTest
{

    private BoatBooking _booking = null!;
    private DateTime _startDate;
    private DateTime _endDate;

    [TestInitialize]
    public void Setup()
    {
        _startDate = DateTime.Today.AddDays(1);
        _endDate = DateTime.Today.AddDays(5);

        _booking = new BoatBooking(
            1,
            "Kim",
            1,
            2,
            _startDate,
            _endDate
        );
    }

    [TestMethod]
    public void TestConstructor()
    {
        Assert.AreEqual(1, _booking.ID);
        Assert.AreEqual("Kim", _booking.Name);
        Assert.AreEqual(1, _booking.MemberId);
        Assert.AreEqual(2, _booking.BoatId);
        Assert.AreEqual(_startDate, _booking.StartDate);
        Assert.AreEqual(_endDate, _booking.EndDate);
        Assert.AreEqual("Pending", _booking.Status);
        Assert.IsTrue(_booking.IsAvailable);
    }

    [TestMethod]
    public void TestIsAvailable()
    {
        Assert.IsTrue(_booking.IsAvailable);
    }

    [TestMethod]
    public void TestValidDate()
    {
        Assert.IsTrue(_booking.CheckDate());
    }

    [TestMethod]
    public void TestInvalidEndDate()
    {
        _booking.EndDate = _booking.StartDate.AddDays(-1);

        Assert.IsFalse(_booking.CheckDate());
    }

    [TestMethod]
    public void TestInvalidStartDate()
    {
        _booking.StartDate = DateTime.Today.AddDays(-1);

        Assert.IsFalse(_booking.CheckDate());
    }

    [TestMethod]
    public void TestSameDate()
    {
        _booking.EndDate = _booking.StartDate;

        Assert.IsFalse(_booking.CheckDate());
    }

    [TestMethod]
    public void TestConfirm()
    {
        _booking.Confirm();

        Assert.AreEqual("Confirmed", _booking.Status);
    }

    [TestMethod]
    public void TestCancel()
    {
        _booking.Cancel();

        Assert.AreEqual("Cancelled", _booking.Status);
    }

    [TestMethod]
    public void TestConfirmNotAvailable()
    {
        _booking.IsAvailable = false;

        Assert.ThrowsExactly<InvalidOperationException>(
            () => _booking.Confirm());
    }

    [TestMethod]
    public void TestConfirmInvalidDate()
    {
        _booking.EndDate = _booking.StartDate.AddDays(-1);

        Assert.ThrowsExactly<InvalidOperationException>(
            () => _booking.Confirm());
    }

    [TestMethod]
    public void TestToString()
    {
        string result = _booking.ToString();

        Assert.Contains("Kim", result);
        Assert.Contains("Pending",result);
    }
}