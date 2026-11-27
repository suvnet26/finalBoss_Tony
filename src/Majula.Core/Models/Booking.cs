using System;

namespace Majula.Core.Models;

public class Booking
{
    public int Id { get; private set; }
    public int CustomerId { get; set; }
    public DateTime OrderDate { get; private set;}
    public decimal? TotalPrice { get; set;}
    public bool Paid { get; set; } 
}
