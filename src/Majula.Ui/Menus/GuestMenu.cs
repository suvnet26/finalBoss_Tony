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
            Guest newG = AddNewGuest();
            int success = _guestService.AddGuest(newG);
            break;

        case '2':
            List <Guest> allGuests = _guestService.GetAllGuests();
            GuestDisplay.DisplayCustomers(allGuests);
            break;
        
        case '3':
            while (true)
            {
                Guest selectedGuest = SelectGuest();

                if (selectedGuest == null)
                    break;
                else
                {       
                    GuestDisplay.DisplayGuest(selectedGuest);
                    Helper.PauseToRead();
                    break;
                }
            }
            break;
        default:
            break;
        }
    }

    internal Guest? SelectGuest()
    {
        while (true)
        {
            string search = Helper.AskForNonEmptyString("Ange Förnamn eller Efternamn på Gästen");
            List<Guest> foundGuests = _guestService.SearchGuests(search);
            int foundGuestCount = foundGuests.Count;
            if(foundGuestCount == 0)
            {
                Console.WriteLine("Inga Gäster funna");
                bool newSearch = Helper.AskForYesOrNo("Ny Sökning ?");
                if( newSearch == true)
                    continue;
                else
                    return null;
            }
            else
            {
                GuestDisplay.DisplayFoundGuests(foundGuests);
                int selctedGuest = Helper.AskForIntInRange("Välj Gäst",0,foundGuestCount);
                selctedGuest--;
                if(selctedGuest == -1)
                    return null;
                else
                    return foundGuests[selctedGuest];
            }   
        } 
    }

    internal static Guest AddNewGuest()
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

    // internal static void DisplayCustomers(List<Guest> guests)
    // {
    //      Console.Clear();
    //         Console.WriteLine("==============================================================");
    //         Console.WriteLine("                  HOTEL MAJULA - GÄSTREGISTER");
    //         Console.WriteLine("==============================================================");
    //         Console.WriteLine();

    //         Console.WriteLine($"{"ID",-5} {"Förnamn",-15} {"Efternamn",-20} {"Hemort",-15} {"Medlem",-8}");
    //         Console.WriteLine(new string('-', 67));

    //         foreach (var guest in guests)
    //         {
    //             Console.WriteLine(
    //                 $"{guest.Id,-5} " +
    //                 $"{guest.FName,-15} " +
    //                 $"{guest.LName,-20} " +
    //                 $"{guest.Home,-15} " +
    //                 $"{(guest.Member ? "Ja" : "Nej"),-8}");
    //         }

    //         Console.WriteLine(new string('-', 67));
    //         Console.WriteLine($"Totalt antal registrerade kunder: {guests.Count}");
    //         Console.WriteLine();
    //         Helper.PauseToRead();
    // }

    // internal static void DisplayGuest(Guest guest)
    // {
    //     Console.Clear();
    //     Console.WriteLine("============================================================");
    //     Console.WriteLine("                  HOTEL MAJULA - GÄSTINFORMATION");
    //     Console.WriteLine("============================================================");

    //     Console.WriteLine($"{"Gäst-ID:",-18} {guest.Id}");
    //     Console.WriteLine($"{"Förnamn:",-18} {guest.FName}");
    //     Console.WriteLine($"{"Efternamn:",-18} {guest.LName}");
    //     Console.WriteLine($"{"Adress:",-18} {guest.Adress}");
    //     Console.WriteLine($"{"Ort:",-18} {guest.Home}");
    //     Console.WriteLine($"{"E-post:",-18} {guest.Email}");
    //     Console.WriteLine($"{"Telefon:",-18} {guest.Phone}");

    //     Console.Write($"{"Medlemskap:",-18} ");

    //     if (guest.Member)
    //     {
    //         Console.ForegroundColor = ConsoleColor.Green;
    //         Console.WriteLine("Medlem");
    //     }
    //     else
    //     {
    //         Console.ForegroundColor = ConsoleColor.Yellow;
    //         Console.WriteLine("Ej medlem");
    //     }

    //     Console.ResetColor();
    //     Console.WriteLine("------------------------------------------------------------");
    // }

    // internal static void DisplayFoundGuests(List<Guest> foundGuests)

    // {
    //     Console.WriteLine("\n====== SÖKRESULTAT ======");
    //     Console.WriteLine($"Antal gäster: {foundGuests.Count}\n");

    //     for (int i = 0; i < foundGuests.Count; i++)
    //     {
    //         Guest guest = foundGuests[i];

    //         Console.WriteLine(
    //             $"[{i + 1}] {guest.FName} {guest.LName} | {guest.Phone}");
    //     }

    //     Console.WriteLine("\n[0] Avbryt");
    //     Console.WriteLine("========================");
    // }

}
