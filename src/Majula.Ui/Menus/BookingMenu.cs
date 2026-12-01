using System.ComponentModel;
using HelperLib;
using Majula.Core.Models;
using Majula.Core.Services;
namespace Majula.Ui.Menus;

public class BookingMenu
{
    private readonly BookingService bookingService;
    private readonly GuestService guestService;
    private readonly RoomService roomService;

    public BookingMenu(BookingService bookingService,GuestService guestService,RoomService roomService)
    {
        this.bookingService = bookingService;
        this.guestService = guestService;
        this.roomService = roomService;
    }

    public void ShowBookingMenu()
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
            
            Console.WriteLine("Ny Bokning");
            bool existingGuest = Helper.AskForYesOrNo("[ Y / N ] -- Har du varit gäst hos oss innan?");

            int guestId;

            if(existingGuest == true)
            {
                List <Guest> allGuests = guestService.GetAllGuests();
                GuestMenu.DisplayCustomers(allGuests);
                //Behöver ett mer precis metod här för att bara 
                //välja existerendae kunder om det finns luckor
                guestId = Helper.AskForIntInRange("Välj KundId",1, allGuests.Count);  
            }
            else
            {
                Guest newGuest = GuestMenu.CreateNewGuest();
                bool success = guestService.CreateGuest(newGuest);
                Console.WriteLine($"Customer added :{success}");
                //Hämta hem lastid här i en query!!!!
                //guestId = Lastid tjofräs
            }

            //Skall skriva ut gästen här så det är tydligt att man jobbar med rätt kund.

            while (true)
            {
                DateTime checkIn = Helper.AskForDate("Ange önskat InCheckningsDatum");
                DateTime checkOut = Helper.AskForDate("Ange önskat UtCheckningsDatum");
                bool validDate = bookingService.ValidDateCheck(checkIn,checkOut);
                if (validDate == true)
                {
                    int nightsBooked = bookingService.NumberOfNights(checkIn,checkOut);
                    Console.WriteLine($"Du har bokat {nightsBooked} nätter");
                    break;
                }  
                else
                    Console.WriteLine("datum stämmer ej");
            }
        
           
            
            //Query för att hämta alla lediga rum för perioden....med priser rumstyp och dylikt
            int roomdId;

            //Bekräfta bokningen med en utskrift av all info Bekräfta Yes/No...

            //Här körs master Query för allt först en Booking , 
            //spara bookin.id till nästa steg RTB där läggs datum in vilket rum och ev bekräfta pris.


            break;

        case '2':
            //
            break;

        default:
            break;
        }
    }


}
