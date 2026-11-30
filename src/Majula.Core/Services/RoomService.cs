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

}
