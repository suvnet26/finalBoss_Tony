using System.ComponentModel;
using HelperLib;
using Majula.Core.Models;
using Majula.Core.Services;
namespace Majula.Ui.Menus;

public class BookingMenu
{
    private readonly BookingService _bookingService;
    private readonly GuestService _guestService;
    private readonly RoomService _roomService;

    public BookingMenu(
        BookingService incomingBookingService,
        GuestService incomingGuestService,
        RoomService incomingRoomService)
    {
        _bookingService = incomingBookingService;
        _guestService = incomingGuestService;
        _roomService = incomingRoomService;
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
            Console.WriteLine("Ny Bokning");
            bool existingGuest = Helper.AskForYesOrNo("Har du varit gäst hos oss innan?");

            int guestId;
            DateTime checkIn;
            DateTime checkOut;
            int nightsBooked = 0;
            if(existingGuest == true)
            {
                while (true)
                {
                    List <Guest> allGuests = _guestService.GetAllGuests();
                    GuestMenu.DisplayCustomers(allGuests);
                    guestId = Helper.AskForInt("Välj Gäst Id:"); 
                    bool checkGuestId = _guestService.GuestExist(guestId);
                    if(checkGuestId == true)
                        break;
                    else
                    {
                        Console.WriteLine($"Gäst {guestId} är ej giltigt");
                        Helper.PauseToRead();
                    }
                }
            }
            else
            {
                Guest newGuest = GuestMenu.CreateNewGuest();
                bool success = _guestService.CreateGuest(newGuest);
                Console.WriteLine($"Customer added :{success}");
                guestId = newGuest.Id;
            }

            Guest guest = _guestService.GetSingleGuest(guestId);
            GuestMenu.DisplayGuest(guest);
            bool correct = Helper.AskForYesOrNo("Korrekt Gäst?");
            if(correct == true)
            {
                checkIn = Helper.AskForDate("Ange InCheckningsDatum");
                checkOut = Helper.AskForDate("Ange UtCheckningsDatum");
                bool validDate = _bookingService.ValidDateCheck(checkIn,checkOut);
                if (validDate == true)
                {
                    nightsBooked = _bookingService.NumberOfNights(checkIn,checkOut);
                    Console.WriteLine($"Du har valt {nightsBooked} nätter");
                    Helper.PauseToRead();
                }  
                else
                    Console.WriteLine("datum stämmer ej");
            }
            else
                break;

            DateTime orderDate = Helper.AskForDate("Ange BokningsDatum:");

            while (true)
            {
                //Query för att hämta alla lediga rum för perioden....med priser rumstyp och dylikt
                List<QueryRecords.FreeRooms> freeRooms = _roomService.GetFreeRoomsForPeriod(checkIn,checkOut);
                RoomMenu.DisplayFreeRooms(freeRooms);
                int roomId = Helper.AskForInt("Val av RumsId");

                QueryRecords.FreeRooms? selectedRoom = freeRooms.FirstOrDefault(room => room.RoomId == roomId);
                if( selectedRoom != null)
                {
                    decimal roomPrice = selectedRoom.ListPrice;
                    bool askedprice = Helper.AskForYesOrNo($"Accepetera Pris: {selectedRoom.ListPrice}");
                    
                    if (askedprice == false)
                    {
                        roomPrice = Helper.AskForDecimal("Ange Nytt Pris:");
                    }

                    bool checkPrice = _bookingService.CheckPrice(roomPrice);
                    if(checkPrice == true)
                    {
                        decimal totalCost = _bookingService.CalculateTotalCost(nightsBooked, roomPrice);
                        DisplayBookingSummary(guest, selectedRoom, checkIn,
                        checkOut, orderDate, nightsBooked, roomPrice, totalCost);
                        bool confirmBooking = Helper.AskForYesOrNo("Bekräfta bokningen?");
                        if (confirmBooking == true)
                        {
                            int bookingId = _bookingService.MakeBookingOnDb(guestId,orderDate);
                            int bonfire = _bookingService.AddRoomToBooking(bookingId,selectedRoom.RoomId,checkIn,checkOut,roomPrice); 
                            if(bonfire != 0)
                                {
                                    Console.WriteLine("🔥");
                                    
                                }
                                
                            break;
                        }
                        
                    }
                }    
            }
            break;


        case '2':
            //
            break;

        default:
            break;
        }
    }

    private static void DisplayBookingSummary(
    Guest guest,
    QueryRecords.FreeRooms selectedRoom,
    DateTime checkIn,
    DateTime checkOut,
    DateTime orderDate,
    int nightsBooked,
    decimal roomPrice,
    decimal totalCost)
    {
        Console.Clear();

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("HOTEL MAJULA - BEKRÄFTA BOKNING");
        Console.ResetColor();
        Console.WriteLine(new string('=', 55));

        Console.WriteLine("GÄSTUPPGIFTER");
        Console.WriteLine(new string('-', 55));

        Console.WriteLine($"Gäst-ID:          {guest.Id}");
        Console.WriteLine($"Namn:             {guest.FName} {guest.LName}");
        Console.WriteLine($"Adress:           {guest.Adress}");
        Console.WriteLine($"Ort:              {guest.Home}");
        Console.WriteLine($"Telefon:          {guest.Phone}");
        Console.WriteLine($"E-post:           {guest.Email}");
        Console.WriteLine($"Medlem:           {(guest.Member ? "Ja" : "Nej")}");

        Console.WriteLine(new string('=', 55));
        Console.WriteLine("BOKNINGSUPPGIFTER");
        Console.WriteLine(new string('-', 55));

        Console.WriteLine($"Rums-ID:          {selectedRoom.RoomId}");
        Console.WriteLine($"Rumsnummer:       {selectedRoom.RoomNumber}");
        Console.WriteLine($"Rumstyp:          {selectedRoom.RoomType}");
        Console.WriteLine($"Beskrivning:      {selectedRoom.Description}");
        Console.WriteLine($"Bokningsdatum:    {orderDate:yyyy-MM-dd}");
        Console.WriteLine($"Incheckning:      {checkIn:yyyy-MM-dd}");
        Console.WriteLine($"Utcheckning:      {checkOut:yyyy-MM-dd}");
        Console.WriteLine($"Antal nätter:     {nightsBooked}");

        Console.WriteLine(new string('=', 55));
        Console.WriteLine("PRISUPPGIFTER");
        Console.WriteLine(new string('-', 55));

        Console.WriteLine($"Ordinarie pris:   {selectedRoom.ListPrice:N2} kr/natt");
        Console.WriteLine($"Avtalat pris:     {roomPrice:N2} kr/natt");

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"TOTALPRIS:        {totalCost:N2} kr");
        Console.ResetColor();

        Console.WriteLine(new string('=', 55));
    }


}
