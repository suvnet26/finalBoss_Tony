using Majula.Core.Models;
using Majula.Core.Interfaces;
using QR = Majula.Core.Models.QueryRecords;
using System.Diagnostics.CodeAnalysis;
namespace Majula.Core.Services;

public class RoomService
{
    private readonly IRoomRepository _roomRepo;

    public RoomService(IRoomRepository incomingRepo)
    {
        _roomRepo = incomingRepo;
    }

    /// <summary>
    /// Ändrar rummets driftstatus. Ett rum kan alltid återaktiveras,
    /// men får endast tas ur drift om det saknar aktiva bokningar.
    /// </summary>
    public void ChangeRoomOperationalStatus(int roomNumber, bool isOperational)
    {
        if (isOperational == true)
        {
            bool activeBooking = HasActiveBookings(roomNumber);

            if (activeBooking == false)
                ToggleRoomOperational(roomNumber);
        }
        else
            ToggleRoomOperational(roomNumber);
    }

    /// <inheritdoc cref="IRoomRepository.GetAllRooms"/>
    public List<QR.AllRooms> GetAllRooms()
    {
        return _roomRepo.GetAllRooms();
    }

    /// <inheritdoc cref="IRoomRepository.GetBookedRoomsForPeriod"/>
    public List<QR.BookedRooms> GetBookedRoomsForPeriod(DateTime checkIn, DateTime checkOut)
    {
        return _roomRepo.GetBookedRoomsForPeriod(checkIn, checkOut);
    }

    /// <inheritdoc cref="IRoomRepository.GetFreeRoomsForPeriod"/>
    public List<QR.FreeRooms> GetFreeRoomsForPeriod(DateTime checkIn, DateTime checkOut, DateTime orderDate)
    {
        return _roomRepo.GetFreeRoomsForPeriod(checkIn, checkOut, orderDate);
    }

    /// <inheritdoc cref="IRoomRepository.SetRoomPrice"/>
    public bool SetRoomPrice(int roomTypeId, decimal price, DateTime startDate)
    {
        return _roomRepo.SetRoomPrice(roomTypeId, price, startDate);
    }

    /// <inheritdoc cref="IRoomRepository.GetAllRoomTypesWithPrice"/>
    public List<QR.RoomTypesWithPrice> GetAllRoomTypesWithPrice()
    {
        return _roomRepo.GetAllRoomTypesWithPrice();
    }

    /// <inheritdoc cref="IRoomRepository.InsertNewRoom"/>
    public int InsertNewRoom(int roomTypeId, int roomNumber)
    {
        return _roomRepo.InsertNewRoom(roomTypeId, roomNumber);
    }

    /// <inheritdoc cref="IRoomRepository.UpdateDescription"/>
    public int UpdateDescription(int roomTypeId, string newDescription)
    {
        return _roomRepo.UpdateDescription(roomTypeId, newDescription);
    }

    /// <inheritdoc cref="IRoomRepository.HasActiveBookings"/>
    public bool HasActiveBookings(int roomNumber)
    {
        return _roomRepo.HasActiveBookings(roomNumber);
    }

    /// <inheritdoc cref="IRoomRepository.ToggleRoomOperational"/>
    public bool ToggleRoomOperational(int roomNumber)
    {
        return _roomRepo.ToggleRoomOperational(roomNumber);
    }

}
