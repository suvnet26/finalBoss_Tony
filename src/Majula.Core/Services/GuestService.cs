using Majula.Core.Models;
using Majula.Core.Interfaces;
namespace Majula.Core.Services;

public class GuestService
{
    private readonly IGuestRepository _guestRepo;

    public GuestService(IGuestRepository incomingRepo)
    {
        _guestRepo = incomingRepo;
    }

    /// <inheritdoc cref="IGuestRepository.AddGuest"/>
    public int AddGuest(Guest guest)
    {
        return _guestRepo.AddGuest(guest);
    }

    /// <inheritdoc cref="IGuestRepository.GetAllGuests"/>
    public List<Guest> GetAllGuests()
    {
        return _guestRepo.GetAllGuests();
    }

    /// <inheritdoc cref="IGuestRepository.GetSingleGuest"/>
    public Guest GetSingleGuest(int guestId)
    {
        return _guestRepo.GetSingleGuest(guestId);
    }

    /// <inheritdoc cref="IGuestRepository.GuestExist"/>
    public bool GuestExist(int guestId)
    {
        return _guestRepo.GuestExist(guestId);
    }

    /// <inheritdoc cref="IGuestRepository.SearchGuests"/>
    public List<Guest> SearchGuests(string search)
    {
        return _guestRepo.SearchGuests(search);
    }

}
