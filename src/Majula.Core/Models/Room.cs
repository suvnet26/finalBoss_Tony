namespace Majula.Core.Models;

public class Room
{
    public int Id { get; private set; }
    public int Number { get; set; }
    public int RoomTypeId { get; set; }
    public bool IsAvailableForBooking { get; set; }
}
