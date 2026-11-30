using Majula.Core.Models;
using Majula.Core.Interfaces;
namespace Majula.Core.Services;

public class BookingService
{
    private readonly IBookingRepository bookingRepository;

    public BookingService(IBookingRepository bookingRepository)
    {
        this.bookingRepository = bookingRepository;
    }
}
