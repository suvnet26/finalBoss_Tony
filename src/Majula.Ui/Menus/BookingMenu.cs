using HelperLib;
using Majula.Core.Models;
using Majula.Core.Services;
namespace Majula.Ui.Menus;

public class BookingMenu
{
    private readonly BookingService bookingService;

    public BookingMenu(BookingService bookingRepository)
    {
        this.bookingService = bookingRepository;
    }

    public static void ShowBookingMenu()
    {
        Console.Clear();
        Console.WriteLine("================================");
        Console.WriteLine("      HOTEL MAJULA - BOKNINGAR");
        Console.WriteLine("================================");
        Console.WriteLine();
        Console.WriteLine("1. Skapa bokning");
        Console.WriteLine("2. Visa alla bokningar");
        Console.WriteLine("3. Sök bokning");
        Console.WriteLine("4. Ändra bokning");
        Console.WriteLine("5. Avboka bokning");
        Console.WriteLine();
        Console.WriteLine("0. Tillbaka");
        Console.WriteLine("================================");
        Console.Write("Välj alternativ: ");

        ConsoleKeyInfo choice  = Console.ReadKey(true);

        switch (choice.KeyChar)
        {
        case '1':
            //Bokning.....
            //Behov Ny eller Existerande kund yes or no metod
            //plocka id nummeret ifrån kunden
            //nästa steg skapa bokning
            break;

        case '2':
            //
            break;

        default:
            break;
        }
    }


}
