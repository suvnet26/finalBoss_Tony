using Majula.Core.Services;
using Majula.Core.Interfaces;
using Majula.Infrastructure.Repositories;


namespace Majula.Tests;

public class HotelMajulaTests
{
    [Fact]
    public void Add_CheckRoomPrice()
    {
        //arrange

        IBookingRepository bookingRepository = new BookingRepository();
        BookingService bookingService = new(bookingRepository);

        bool expected = true;

        //act
        bool actual = bookingService.CheckPrice(0.01m); 

        //assert

        Assert.Equal(expected,actual);
    }

    [Theory]
    [InlineData("2026-12-12","2026-12-12",false)]
    [InlineData("2026-12-12","2026-12-15",true)]
    [InlineData("2026-12-12","2026-12-13",true)]
    [InlineData("2026-12-12","2026-12-11",false)]
    public void CheckForValidDates(DateTime cIn, DateTime cOut, bool expected)
    {
        //Arrange
        IBookingRepository bookingRepository = new BookingRepository();
        BookingService bookingService = new(bookingRepository);

        //Act
        bool actual = bookingService.ValidDateCheck(cIn,cOut);

        //Assert
        Assert.Equal(expected,actual);
    }
}
