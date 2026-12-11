using Majula.Core.Models;

namespace Majula.Core.Interfaces; 

public interface IGuestRepository
{
    /// <summary>
    /// Registrerar en ny gäst utifrån ett Guest-objekt.
    /// Returnerar Gästens Id.
    /// </summary>
    int AddGuest(Guest guest);


    /// <summary>
    /// Hämtar ut alla Gäster sorterade på dess Id.
    /// Returnerar en List med samtliga gäster.
    /// </summary>
    List<Guest> GetAllGuests();
    

    /// <summary>
    /// Hämtar ut all Info om en enskild gäst, på dess ID nummer.
    /// Returnerar ett Guest objekt.
    /// </summary>
    Guest GetSingleGuest(int guestId);


    /// <summary>
    /// Kontrollerar om en gäst med angivet ID finns registrerad.
    /// Returnerar true om gästen finns, annars false.
    /// </summary>
    bool GuestExist(int guestId);


    /// <summary>
    /// Söker en gäst på en del av För/Efternamn.
    /// Returnerar en List med funna gäster.
    /// </summary>
    List<Guest> SearchGuests(string search);
}
