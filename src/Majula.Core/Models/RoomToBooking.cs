using System;

namespace Majula.Core.Models;

public class RoomToBooking
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public int RoomId { get; set; }
    public DateTime BookedCheckIn { get; set; }
    public DateTime BookedCheckout { get; set; }
    public DateTime? ActualCheckIn { get; set; }
    public DateTime? ActualCheckOut { get; set; }
    public decimal Price { get; set; }
    public int StatusId { get; set; }
}
