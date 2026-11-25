using System;

namespace Majula.Core.Models;

public class Review
{
    public int BookingId { get; set; }
    public string Comment { get; set; }
    public int Rating { get; set; }
    public DateTime Date { get; set; }
}
