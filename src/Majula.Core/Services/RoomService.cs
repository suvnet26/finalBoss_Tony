using Majula.Core.Models;
using Majula.Core.Interfaces;
using QR = Majula.Core.Models.QueryRecords;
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

}
