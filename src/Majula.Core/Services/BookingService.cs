using Majula.Core.Models;
using Majula.Core.Interfaces;
namespace Majula.Core.Services;

public class BookingService
{
    private readonly IBookingRepository bookingRepository;

    public BookingService(IBookingRepository bookingRepository)
    {
        this.bookingRepository = bookingRepository;
    }

    public bool ValidDateCheck(DateTime checkIn, DateTime checkOut)
    {
        if(checkIn < checkOut)
            return true;
        else
            return false;
    }

    public int NumberOfNights(DateTime checkIn, DateTime checkOut)
    {
        TimeSpan nights = checkOut - checkIn;

        return nights.Days;
    }

    public decimal CalculateTotalCost(int nights, decimal bookedPrice)
    {
        decimal totalCost = nights * bookedPrice;
        return totalCost;
    }

    public int MakeBookingOnDb(int guestId,DateTime orderDate)
    {
        return bookingRepository.MakeBookingOnDb(guestId,orderDate);
    }

    public bool CheckPrice(decimal roomPrice)
    {
        if(roomPrice >= 0)
            return true;
        else
            return false;
    }

    public int AddRoomToBooking(int bookingId, 
    int roomId, DateTime checkIn, DateTime checkOut,
    decimal pricePerNight)
    {
        return bookingRepository.AddRoomToBooking(bookingId,roomId,checkIn,checkOut,pricePerNight);
    }
    
}
