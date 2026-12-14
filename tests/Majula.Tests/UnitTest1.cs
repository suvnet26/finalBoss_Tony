using Majula.Core.Services;
using Majula.Core.Interfaces;
using Majula.Infrastructure.SqlRepositories;
using Majula.Infrastructure.DbConnection;
using Majula.Core.Enums;
using HelperLib;
using Majula.Tests.Fakes;
using Majula.Core.Models;


namespace Majula.Tests;

public class HotelMajulaTests
{
    private DbConnectionCentral db = new();

    [Theory]
    [InlineData(0.01, true)]
    [InlineData(10000, true)]
    [InlineData(-0.01, false)]
    [InlineData(9999, true)]
    [InlineData(10001, false)]
    [InlineData(0, true)]
    public void Test_CheckPrice(decimal price, bool expected)
    {
        //arrange
        IBookingRepository bookingRepository = new BookingSqlRepository();
        BookingService bookingService = new(bookingRepository);

        //act
        bool actual = bookingService.CheckPrice(price);

        //assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("2026-12-12", "2026-12-12", false)]
    [InlineData("2026-12-12", "2026-12-15", true)]
    [InlineData("2026-12-12", "2026-12-13", true)]
    [InlineData("2026-12-12", "2026-12-11", false)]
    public void Test_ValidBookingDates(DateTime cIn, DateTime cOut, bool expected)
    {
        Console.WriteLine(Directory.GetCurrentDirectory());
        //Arrange
        IBookingRepository bookingRepository = new BookingSqlRepository();
        BookingService bookingService = new(bookingRepository);

        //Act
        bool actual = bookingService.ValidDateCheck(cIn, cOut);

        //Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("2026-12-12", "2026-12-12", 0)]
    [InlineData("2026-12-15", "2026-12-12", -3)]
    [InlineData("2026-12-13", "2026-12-12", -1)]
    [InlineData("2026-12-11", "2026-12-12", 1)]

    public void Test_NumberOfNightsCounter(DateTime cIn, DateTime cOut, int expected)
    {
        //Arrange
        IBookingRepository bookingRepository = new BookingSqlRepository();
        BookingService bookingService = new(bookingRepository);

        //Act
        int actual = bookingService.NumberOfNights(cIn, cOut);

        //Assert
        Assert.Equal(expected, actual);
    }


    [Theory]
    [InlineData(BookingStatus.CheckedIn, BookingStatus.CheckedOut, true)]
    [InlineData(BookingStatus.Reserved, BookingStatus.Cancelled, true)]
    [InlineData(BookingStatus.Reserved, BookingStatus.CheckedIn, true)]
    [InlineData(BookingStatus.Reserved, BookingStatus.CheckedOut, false)]
    [InlineData(BookingStatus.CheckedOut, BookingStatus.CheckedIn, false)]
    [InlineData(BookingStatus.CheckedIn, BookingStatus.Reserved, false)]
    [InlineData(BookingStatus.Cancelled, BookingStatus.Cancelled, false)]
    [InlineData(BookingStatus.CheckedOut, BookingStatus.Cancelled, false)]

    public void Test_CanChangeStatus(
        BookingStatus currentStatus,
        BookingStatus newStatus,
        bool actual)
    {
        //Arrange
        IBookingRepository bookingRepository = new BookingSqlRepository();
        BookingService bookingService = new(bookingRepository);
        //Act
        bool expected = bookingService.CanChangeStatus(currentStatus, newStatus);
        //Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(1, true)]
    [InlineData(2, true)]
    [InlineData(4, false)]

    public void Test_GuestExist(int guestId, bool expected)
    {
        //Arrange
        IGuestRepository gRepo = new FakeGuestRepo();
        GuestService guestService = new(gRepo);
        //Act
        bool actual = guestService.GuestExist(guestId);
        //Assert
        Assert.Equal(expected, actual);
    }


    [Theory]
    [InlineData(0, true)]
    [InlineData(-1, false)]
    [InlineData(+1, true)]

    public void Test_IsDateTodayOrLater(int days, bool expected)
    {
        //Arrange
        IBookingRepository bRepo = new BookingSqlRepository();
        BookingService bService = new BookingService(bRepo);
        //Act
        DateTime testDate = DateTime.Today.AddDays(days);
        bool actual = bService.IsDateTodayOrLater(testDate);
        //Assert
        Assert.Equal(expected, actual);
    }

}