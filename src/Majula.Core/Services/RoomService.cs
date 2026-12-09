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

    public List<QR.AllRooms> GetAllRooms()
    {
        return _roomRepo.GetAllRooms();
    }

    public List<QR.BookedRooms>GetBookedRoomsForPeriod(DateTime checkIn, DateTime checkOut)
    {
        return _roomRepo.GetBookedRoomsForPeriod(checkIn, checkOut);
    }

    public List<QR.FreeRooms>GetFreeRoomsForPeriod(DateTime checkIn, DateTime checkOut,DateTime orderDate)
    {
        return _roomRepo.GetFreeRoomsForPeriod(checkIn, checkOut,orderDate);
    }

    public bool SetRoomPrice(int roomTypeId, decimal price, DateTime startDate)
    {
        return _roomRepo.SetRoomPrice(roomTypeId,price,startDate);
    }

    public List<QR.RoomTypesWithPrice> GetAllRoomTypesWithPrice()
    {
       return _roomRepo.GetAllRoomTypesWithPrice(); 
    }

    public int  InsertNewRoom(int roomTypeId, int roomNumber)
    {
        return _roomRepo.InsertNewRoom(roomTypeId,roomNumber);
    }

    public int UpdateDescription(int roomTypeId, string newDescription)
    {
        return _roomRepo.UpdateDescription(roomTypeId, newDescription);
    }

}
