using System;

namespace Majula.Core.Models;

public class RoomPrice
{
    public int Id { get; private set; }
    public int RoomTypeId { get; set; }
    public decimal Price { get; set; }
    public DateTime StartDate { get; set; }
}
