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

        ConsoleKeyInfo choice  = Console.ReadKey(true);

        switch (choice.KeyChar)
        {
        case '1':
            Guest newG = CreateNewGuest();
            bool success = _guestService.CreateGuest(newG);
            Console.WriteLine($"Customer added :{success}");
            break;

        case '2':
            List <Guest> allGuests = _guestService.GetAllGuests();
            DisplayCustomers(allGuests);
            break;

        default:
            break;
        }
    }

    internal static Guest CreateNewGuest()
    {
        Guest g  = new();
        Console.WriteLine("Ange:");
        g.FName     = Helper.AskForNonEmptyString("Förnamn:");
        g.LName     = Helper.AskForNonEmptyString("Efternamn:");
        g.Adress    = Helper.AskForNonEmptyString("Adress");
        g.Home      = Helper.AskForNonEmptyString("Hemstad");
        g.Email     = Helper.AskForEmail("Email");
        g.Phone     = Helper.AskForNonEmptyString("Telefon");
        g.Member    = Helper.AskForYesOrNo("Medlem");
        return g;
    }

    internal static void DisplayCustomers(List<Guest> guests)
    {
         Console.Clear();
            Console.WriteLine("==============================================================");
            Console.WriteLine("                  HOTEL MAJULA - GÄSTREGISTER");
            Console.WriteLine("==============================================================");
            Console.WriteLine();

            Console.WriteLine($"{"ID",-5} {"Förnamn",-15} {"Efternamn",-20} {"Hemort",-15} {"Medlem",-8}");
            Console.WriteLine(new string('-', 67));

            foreach (var guest in guests)
            {
                Console.WriteLine(
                    $"{guest.Id,-5} " +
                    $"{guest.FName,-15} " +
                    $"{guest.LName,-20} " +
                    $"{guest.Home,-15} " +
                    $"{(guest.Member ? "Ja" : "Nej"),-8}");
            }

            Console.WriteLine(new string('-', 67));
            Console.WriteLine($"Totalt antal registrerade kunder: {guests.Count}");
            Console.WriteLine();
    }

    internal static void DisplayGuest(Guest guest)
    {
        Console.Clear();
        Console.WriteLine("============================================================");
        Console.WriteLine("                  HOTEL MAJULA - GÄSTINFORMATION");
        Console.WriteLine("============================================================");

        Console.WriteLine($"{"Gäst-ID:",-18} {guest.Id}");
        Console.WriteLine($"{"Förnamn:",-18} {guest.FName}");
        Console.WriteLine($"{"Efternamn:",-18} {guest.LName}");
        Console.WriteLine($"{"Adress:",-18} {guest.Adress}");
        Console.WriteLine($"{"Ort:",-18} {guest.Home}");
        Console.WriteLine($"{"E-post:",-18} {guest.Email}");
        Console.WriteLine($"{"Telefon:",-18} {guest.Phone}");

        Console.Write($"{"Medlemskap:",-18} ");

        if (guest.Member)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Medlem");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Ej medlem");
        }

        Console.ResetColor();
        Console.WriteLine("------------------------------------------------------------");
    }
}
