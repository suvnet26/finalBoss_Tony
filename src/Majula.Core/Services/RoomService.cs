using Majula.Core.Models;
using Majula.Core.Interfaces;
namespace Majula.Core.Services;

public class RoomService
{
    private readonly IRoomRepository roomRepository;

    public RoomService(IRoomRepository roomRepository)
    {
        this.roomRepository = roomRepository;
    }

    public List<QueryRecords.AllRooms> GetAllRooms()
    {
        return roomRepository.GetAllRooms();
    }

    public List<QueryRecords.GetBookedRoomsForPeriod>GetBookedRoomsForPeriod(DateTime checkIn, DateTime checkOut)
    {
        return roomRepository.GetBookedRoomsForPeriod(checkIn, checkOut);
    }

    public List<QueryRecords.GetFreeRoomsForPeriod>GetFreeRoomsForPeriod(DateTime checkIn, DateTime checkOut)
    {
        return roomRepository.GetFreeRoomsForPeriod(checkIn, checkOut);
    }

}
