using HelperLib;
using Majula.Core.Models;
using Majula.Core.Service;
namespace Majula.Ui.Menus;

public class CustomerMenu
{   
    private readonly GuestService guestService;

    public CustomerMenu(GuestService guestRepository)
    {
        this.guestService = guestRepository;
    }

    public void ShowCustomerMenu()
    {
        Console.Clear();
        Console.WriteLine("================================");
        Console.WriteLine("       HOTEL MAJULA - KUNDER");
        Console.WriteLine("================================");
        Console.WriteLine();
        Console.WriteLine("1. Registrera ny kund");
        Console.WriteLine("2. Visa alla kunder");
        Console.WriteLine("3. Sök kund");
        Console.WriteLine("4. Uppdatera kunduppgifter");
        Console.WriteLine("5. Ta bort kund");
        Console.WriteLine();
        Console.WriteLine("0. Tillbaka");
        Console.WriteLine("================================");
        Console.Write("Välj alternativ: ");

        ConsoleKeyInfo choice  = Console.ReadKey(true);

        switch (choice.KeyChar)
        {
        case '1':
            Guest newG = CreateNewGuest();
            bool success = guestService.CreateGuest(newG);
            Console.WriteLine($"Customer added :{success}");
            break;

        case '2':
            List <Guest> allGuests = guestService.GetAllGuests();
            DisplayCustomers(allGuests);
            break;

        default:
            break;
        }
    }

    private Guest CreateNewGuest()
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

    private void DisplayCustomers(List<Guest> guests)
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
}
