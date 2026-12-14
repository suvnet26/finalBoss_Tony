using HelperLib;
using Majula.Core.Models;
using Majula.Core.Services;
namespace Majula.Ui.Menus;

public class GuestMenu
{
    private readonly GuestService _guestService;

    public GuestMenu(GuestService incomingGuestService)
    {
        _guestService = incomingGuestService;
    }

    public void ShowGuestMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("================================");
            Console.WriteLine("       HOTEL MAJULA - GÄSTER");
            Console.WriteLine("================================");
            Console.WriteLine();
            Console.WriteLine("1. Registrera ny gäst");
            Console.WriteLine("2. Visa alla gäster");
            Console.WriteLine("3. Sök gäst");
            Console.WriteLine("4. Uppdatera kunduppgifter");
            Console.WriteLine("5. Ta bort gäst");
            Console.WriteLine();
            Console.WriteLine("0. Tillbaka");
            Console.WriteLine("================================");
            Console.Write("Välj alternativ: ");


            ConsoleKeyInfo choice = Console.ReadKey(true);

            switch (choice.KeyChar)
            {
                case '1':
                    Guest newG = AddNewGuest();
                    int success = _guestService.AddGuest(newG);
                    break;

                case '2':
                    List<Guest> allGuests = _guestService.GetAllGuests();
                    GuestDisplay.DisplayCustomers(allGuests);
                    break;

                case '3':
                    Guest? selectedGuest = SelectGuest();
                    if (selectedGuest != null)
                    {
                        GuestDisplay.DisplayGuest(selectedGuest);
                        Helper.PauseToRead();
                    }
                    break;

                case '0':
                    return;

                default:
                    break;
            }
        }
    }
    internal Guest? SelectGuest()
    {
        while (true)
        {
            string search = Helper.AskForNonEmptyString("Ange Förnamn eller Efternamn på Gästen");
            List<Guest> foundGuests = _guestService.SearchGuests(search);
            int foundGuestCount = foundGuests.Count;
            if (foundGuestCount == 0)
            {
                Console.WriteLine("Inga Gäster funna");
                bool newSearch = Helper.AskForYesOrNo("Ny Sökning ?");
                if (newSearch == true)
                    continue;
                else
                    return null;
            }
            else
            {
                GuestDisplay.DisplayFoundGuests(foundGuests);
                int selctedGuest = Helper.AskForIntInRange("Välj Gäst", 0, foundGuestCount);
                selctedGuest--;
                if (selctedGuest == -1)
                    return null;
                else
                    return foundGuests[selctedGuest];
            }
        }
    }

    internal static Guest AddNewGuest()
    {
        Guest g = new();
        Console.WriteLine("Ange:");
        g.FName = Helper.AskForNonEmptyString("Förnamn:");
        g.LName = Helper.AskForNonEmptyString("Efternamn:");
        g.Adress = Helper.AskForNonEmptyString("Adress");
        g.Home = Helper.AskForNonEmptyString("Hemstad");
        g.Email = Helper.AskForEmail("Email");
        g.Phone = Helper.AskForNonEmptyString("Telefon");
        g.Member = Helper.AskForYesOrNo("Medlem");
        return g;
    }
}
