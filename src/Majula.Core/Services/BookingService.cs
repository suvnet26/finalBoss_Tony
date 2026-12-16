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

    /// <inheritdoc cref="IBookingRepository.CreateBookingWithRoom"/>
    public bool CreateBookingWithRoom( int guestId,    DateTime orderDate, 
                                            int roomId,     DateTime checkIn, 
                                            DateTime checkOut,  decimal pricePerNight)
    {
        return _bookingRepo.CreateBookingWithRoom(guestId,orderDate,roomId,checkIn,checkOut,pricePerNight);
    }

    /// <inheritdoc cref="IBookingRepository.AddRoomToBooking"/>
    public bool AddRoomToBooking(int bookingId, 
    int roomId, DateTime checkIn, DateTime checkOut,
    decimal pricePerNight)
    {
        return _bookingRepo.AddRoomToBooking(bookingId,roomId,checkIn,checkOut,pricePerNight);
    }

    /// <inheritdoc cref="IBookingRepository.GetGuestBookings"/>
    public List<QR.GuestBooking> GetGuestBookings(int guestId)
    {
        return _bookingRepo.GetGuestBookings(guestId);
    }

    /// <inheritdoc cref="IBookingRepository.GetBookedRooms"/>
    public List<QR.BookedRoom> GetBookedRooms(int bookingId)
    {
        return _bookingRepo.GetBookedRooms(bookingId);
    }

    /// <inheritdoc cref="IBookingRepository.CheckInRoom"/>
    public int CheckInRoom(int rTBId, DateTime actualCheckin, int statusId)
    {
        return _bookingRepo.CheckInRoom(rTBId,actualCheckin,statusId);
    }

    /// <inheritdoc cref="IBookingRepository.GetCheckedInRooms"/>
    public List<QR.CheckedInRoom> GetCheckedInRooms()
    {
        return _bookingRepo.GetCheckedInRooms();
    }

    /// <inheritdoc cref="IBookingRepository.CheckoutRoom"/>
    public bool CheckoutRoom(QR.CheckedInRoom room,bool paid)
    {
        return _bookingRepo.CheckoutRoom(room, paid);
    }

    /// <inheritdoc cref="IBookingRepository.LeaveReview"/>
    public bool LeaveReview(QR.CheckedInRoom room, string reviewStr, int rating)
    {
        return _bookingRepo.LeaveReview(room, reviewStr,rating);
    }

    /// <inheritdoc cref="IBookingRepository.GetGuestAllBookings"/>
    public List<QR.GuestBooking> GetGuestAllBookings(int guestId)
    {
        return _bookingRepo.GetGuestAllBookings(guestId);
    }

    /// <inheritdoc cref="IBookingRepository.GetRatingScore"/>
    public decimal GetRatingScore()
    {
        return _bookingRepo.GetRatingScore();
    }

    /// <inheritdoc cref="IBookingRepository.GetLatestReviews"/>
    public List<QR.Review> GetLatestReviews()
    {
        return _bookingRepo.GetLatestReviews();
    }

    /// <inheritdoc cref="IBookingRepository.DashBoardInfo"/>
    public QR.DashBoardInfo DashBoardInfo()
    {
        return _bookingRepo.DashBoardInfo();
    }

    /// <inheritdoc cref="IBookingRepository.IsNotOccupied(int)"/>
    public bool IsNotOccupied(int roomNumber)
    {
        return _bookingRepo.IsNotOccupied(roomNumber);
    }

    //Metoder Affärsregler

    /// <summary>
    /// Validerar att CheckIn ligger minst en dag efter CheckOut
    /// </summary>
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


    /// <summary>
    /// Räknar ut Totalpriset beroende på antal nätter 
    /// överenskommet rumspris, samt ev Medlemsrabatt.
    /// </summary>
    public decimal CalculateTotalCost(int nights, decimal bookedPrice,bool member)
    {   
        decimal totalCost;
        if(member == true)
            totalCost = nights * bookedPrice * 0.9m;
        else
            totalCost = nights * bookedPrice;
        
        return totalCost; 
    }

    /// <summary>
    /// Validerar att rumspriset ligger mellan
    /// 0 och 10 000 kr per natt, inklusive gränsvärdena.
    /// </summary>
    public bool CheckPrice(decimal roomPrice)
    {
        if(roomPrice >= 0 && roomPrice <= 10000)
            return true;
        else
            return false;
    }

    /// <summary>
    /// Kollar om villkoret är giltigt för att byta tillstånd
    /// enligt gällande affärsregler.
    /// </summary>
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

    
    public bool IsDateTodayOrLater(DateTime inputTime)
    {
        DateTime today = DateTime.Today;

        if (inputTime.Date >= today.Date)
            return true;
        else    
            return false;
    }

}
