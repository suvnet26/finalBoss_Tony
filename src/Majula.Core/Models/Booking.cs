using System;

namespace Majula.Core;

public class Booking
{
    public int Id { get; private set; }
    public int CustomerId { get; set; }
    public DateTime CheckIn { get; set; }
    public DateTime CheckOut { get; set; }
    public DateTime OrderDate { get; private set;}
    public int NumberOfGuests { get; set; }
    public decimal? TotalPrice { get; set;}
    public bool Paid { get; set; }
    public int StatusId{ get; set;}
}
