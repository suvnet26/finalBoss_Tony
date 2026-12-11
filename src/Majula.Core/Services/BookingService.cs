using Majula.Core.Models;
using Majula.Core.Enums;
using Majula.Core.Interfaces;
using QR = Majula.Core.Models.QueryRecords;
namespace Majula.Core.Services;


public class BookingService
{
    private readonly IBookingRepository _bookingRepo;

    public BookingService(IBookingRepository incomingRepo)
    {
        _bookingRepo = incomingRepo;
    }

    //Passthrough
    public bool CreateBookingWithRoom( int guestId,    DateTime orderDate, 
                                            int roomId,     DateTime checkIn, 
                                            DateTime checkOut,  decimal pricePerNight)
    {
        return _bookingRepo.CreateBookingWithRoom(guestId,orderDate,roomId,checkIn,checkOut,pricePerNight);
    }

    public bool AddRoomToBooking(int bookingId, 
    int roomId, DateTime checkIn, DateTime checkOut,
    decimal pricePerNight)
    {
        return _bookingRepo.AddRoomToBooking(bookingId,roomId,checkIn,checkOut,pricePerNight);
    }

    public List<QR.GuestBooking> GetGuestBookings(int guestId)
    {
        return _bookingRepo.GetGuestBookings(guestId);
    }

    public List<QR.BookedRoom> GetBookedRooms(int bookingId)
    {
        return _bookingRepo.GetBookedRooms(bookingId);
    }

    public int CheckInRoom(int rTBId, DateTime actualCheckin, int statusId)
    {
        return _bookingRepo.CheckInRoom(rTBId,actualCheckin,statusId);
    }

    public List<QR.CheckedInRoom> GetCheckedInRooms()
    {
        return _bookingRepo.GetCheckedInRooms();
    }

    public bool CheckoutRoom(QR.CheckedInRoom room)
    {
        return _bookingRepo.CheckoutRoom(room);
    }

    public bool LeaveReview(QR.CheckedInRoom room, string reviewStr, int rating)
    {
        return _bookingRepo.LeaveReview(room, reviewStr,rating);
    }

    public List<QR.GuestBooking> GetGuestAllBookings(int guestId)
    {
        return _bookingRepo.GetGuestAllBookings(guestId);
    }

    public decimal GetRatingScore()
    {
        return _bookingRepo.GetRatingScore();
    }

    public List<QR.Review> GetLatestReviews()
    {
        return _bookingRepo.GetLatestReviews();
    }

    //Metoder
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

    public bool CheckPrice(decimal roomPrice)
    {
        if(roomPrice >= 0)
            return true;
        else
            return false;
    }


    // public bool SetIsOperationalRoom()

    public bool CanChangeStatus(BookingStatus currentStatus, BookingStatus newStatus)
    {
        //Ny status här..
        BookingStatus InputStatus = newStatus;

        
        if (currentStatus == BookingStatus.Reserved && InputStatus == BookingStatus.CheckedIn)
            return true;
        else if (currentStatus == BookingStatus.Reserved && InputStatus == BookingStatus.Cancelled)
            return true;
        else if (currentStatus == BookingStatus.CheckedIn && InputStatus == BookingStatus.CheckedOut)
            return true;
        else
            return false;
    }


    

    
}
