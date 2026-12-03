using Majula.Core.Models;
using Majula.Core.Interfaces;
namespace Majula.Core.Services;

public class RoomService
{
    private readonly IRoomRepository _roomRepo;

    public RoomService(IRoomRepository incomingRepo)
    {
        _roomRepo = incomingRepo;
    }

    public List<QueryRecords.AllRooms> GetAllRooms()
    {
        return _roomRepo.GetAllRooms();
    }

    public List<QueryRecords.BookedRooms>GetBookedRoomsForPeriod(DateTime checkIn, DateTime checkOut)
    {
        return _roomRepo.GetBookedRoomsForPeriod(checkIn, checkOut);
    }

    public List<QueryRecords.FreeRooms>GetFreeRoomsForPeriod(DateTime checkIn, DateTime checkOut)
    {
        return _roomRepo.GetFreeRoomsForPeriod(checkIn, checkOut);
    }

}
