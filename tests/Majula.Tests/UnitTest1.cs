using Majula.Core.Services;
using Majula.Core.Interfaces;
using Majula.Infrastructure.Repositories;
using Majula.Infrastructure.DbConnection;
using Majula.Core.Enums;
using HelperLib;
using Majula.Tests.Fakes;
using Majula.Core.Models;


namespace Majula.Tests;

public class HotelMajulaTests
{
    private DbConnectionCentral db = new();
    
    [Fact]
    public void Test_AcceptedRoomPrice()
    {
        Console.WriteLine(Directory.GetCurrentDirectory());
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
    public void Test_ValidBookingDates(DateTime cIn, DateTime cOut, bool expected)
    {
        Console.WriteLine(Directory.GetCurrentDirectory());
        //Arrange
        IBookingRepository bookingRepository = new BookingRepository();
        BookingService bookingService = new(bookingRepository);

        //Act
        bool actual = bookingService.ValidDateCheck(cIn,cOut);

        //Assert
        Assert.Equal(expected,actual);
    }

    [Theory]
    [InlineData("2026-12-12","2026-12-12",0)]
    [InlineData("2026-12-15","2026-12-12",-3)]
    [InlineData("2026-12-13","2026-12-12",-1)]
    [InlineData("2026-12-11","2026-12-12",1)]

    public void Test_NumberOfNightsCounter(DateTime cIn, DateTime cOut, int expected)
    {
        //Arrange
        IBookingRepository bookingRepository = new BookingRepository();
        BookingService bookingService = new(bookingRepository);

        //Act
        int actual = bookingService.NumberOfNights(cIn,cOut);

        //Assert
        Assert.Equal(expected,actual); 
    }


    [Theory]
    [InlineData(BookingStatus.CheckedIn,BookingStatus.CheckedOut,true)]
    [InlineData(BookingStatus.Reserved,BookingStatus.Cancelled,true)]
    [InlineData(BookingStatus.Reserved,BookingStatus.CheckedIn,true)]
    [InlineData(BookingStatus.Reserved,BookingStatus.CheckedOut,false)]
    [InlineData(BookingStatus.CheckedOut,BookingStatus.CheckedIn,false)]
    [InlineData(BookingStatus.CheckedIn,BookingStatus.Reserved,false)]
    [InlineData(BookingStatus.Cancelled,BookingStatus.Cancelled,false)]
    [InlineData(BookingStatus.CheckedOut,BookingStatus.Cancelled,false)]

    public void Test_CanChangeStatus(
        BookingStatus currentStatus, 
        BookingStatus newStatus,
        bool actual)
    {
        //Arrange
        IBookingRepository bookingRepository = new BookingRepository();
        BookingService bookingService = new(bookingRepository);
        //Act
        bool expected = bookingService.CanChangeStatus(currentStatus,newStatus);
        //Assert
        Assert.Equal(expected,actual);
    }

    [Theory]
    [InlineData(1,true)]
    [InlineData(2,true)]
    [InlineData(4,false)]
    
    public void Test_GuestExist(int guestId,bool actual)
    {
        //Arrange
        IGuestRepository gRepo = new FakeGuestRepo();
        GuestService guestService = new(gRepo);
        //Act
        bool expected = guestService.GuestExist(guestId);
        //Assert
        Assert.Equal(expected, actual);
    }

    // [Theory]
    // [InlineData("Test1",0,10,"11\n5\n",5)]
    // [InlineData("Test2",0,10,"10\n",10)]
    // [InlineData("Test3",0,10,"9\n",9)]
    // [InlineData("Test4",0,10,"-1\n-2\n100\n7\n",7)]

    // public void Test_AskForIntInRange(string questionHere,int minValue, int maxValue)
    // {
    //     try
    //     {
            
    //     }
    //     catch (System.Exception)
    //     {
            
    //         throw;
    //     }
    //     finally
    //     {
            
    //     }
    //     //Arrange
    //     using (var reader = new StringReader("11\n5\n"))
    //     //Act
    //     Console.SetIn(reader);
    //     Helper.AskForIntInRange("Test",0,10);
    //     //Assert
        
    // }



}