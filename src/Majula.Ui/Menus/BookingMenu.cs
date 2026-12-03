using System.ComponentModel;
using System.Runtime.CompilerServices;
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
            BookingFlow(); 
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
    private int SelectGuest()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Ny Bokning");
            int guestId;
            bool existingGuest = Helper.AskForYesOrNo("Har du varit gäst hos oss innan?");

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
                Guest newGuest = GuestMenu.AddNewGuest();
                guestId = _guestService.AddGuest(newGuest);
            }

            Guest guest = _guestService.GetSingleGuest(guestId);
            GuestMenu.DisplayGuest(guest);
            bool correct = Helper.AskForYesOrNo("Korrekt Gäst?");
            if (correct == true)
                    return guestId;  
        }
    }

    private DateTime[] SelectBookingDates()
    {
        while (true)
        {
            DateTime[] bookedDates = new DateTime[2];
            DateTime checkIn = Helper.AskForDate("Ange InCheckningsDatum");
            bookedDates[0] = checkIn;
            DateTime checkOut = Helper.AskForDate("Ange UtCheckningsDatum");
            bookedDates[1] = checkOut;
            bool validDate = _bookingService.ValidDateCheck(checkIn,checkOut);
            if (validDate == true)
            {
                int nightsBooked = _bookingService.NumberOfNights(checkIn,checkOut);
                Console.WriteLine($"Du har valt {nightsBooked} nätter");
                Helper.PauseToRead();
                return bookedDates;
            }  
            else
                Console.WriteLine("datum stämmer ej");
        } 
    }

    private QueryRecords.FreeRooms SelectRoom(DateTime[] bookingDates)
    {
        while (true)
        {
            List<QueryRecords.FreeRooms> freeRooms = _roomService.GetFreeRoomsForPeriod(bookingDates[0],bookingDates[1]);
            RoomMenu.DisplayFreeRooms(freeRooms);
            int roomId = Helper.AskForInt("Val av RumsId");
            QueryRecords.FreeRooms? selectedRoom = freeRooms.FirstOrDefault(room => room.RoomId == roomId);
            if( selectedRoom != null)
                return selectedRoom;
        }
    }

    private decimal SelectRoomPrice(QueryRecords.FreeRooms selectedRoom)

    {
        decimal roomPrice = selectedRoom.ListPrice;
        bool acceptPrice = Helper.AskForYesOrNo($"Accepetera Pris: {selectedRoom.ListPrice}");
        if(acceptPrice == true)
            return roomPrice;

        while (true)
        {
            roomPrice = Helper.AskForDecimal("Ange Nytt Pris:");
            bool checkPrice = _bookingService.CheckPrice(roomPrice);
            if (checkPrice == true)
                return roomPrice;
            else
                Console.WriteLine($"Felaktigt pris: {roomPrice}");      
        }
    }

    public void BookingFlow()
    {
        while (true)
        {
            //Steg 1: Välj Gäst eller skapa en ny Gäst.
            int guestId = SelectGuest();
            Guest guest = _guestService.GetSingleGuest(guestId);

            //Steg 2: Välj Datum för vistelse.
            DateTime[] bookingDates = SelectBookingDates();

            //Steg 3: Välj ett ledigt rum för vistelsen.
            QueryRecords.FreeRooms selectedRoom = SelectRoom(bookingDates);
            int numberOfNights = _bookingService.NumberOfNights(bookingDates[0],bookingDates[1]);

            //Steg 4: Ange Bokingsdatum.
            DateTime orderDate = Helper.AskForDate("Ange BokningsDatum:");
            
            //Steg 5: Sätt pris antigen genom acceptera ListPris eller sätt individuellt
            decimal roomPrice = SelectRoomPrice(selectedRoom);
            decimal totalCost = _bookingService.CalculateTotalCost(numberOfNights,roomPrice);

            //Steg 6: Lista all Info Bekräfta om det är korrekt 
            DisplayBookingSummary(guest,selectedRoom,bookingDates[0],bookingDates[1],orderDate,numberOfNights,roomPrice,totalCost);
            bool confirmBooking = Helper.AskForYesOrNo("Bekräfta bokningen?");

            //Steg 7: Om allt var OK så körs två querys mot dbn !
            if (confirmBooking == true)
            {
                int bookingId = _bookingService.MakeBookingOnDb(guestId,orderDate);
                int bonfire = _bookingService.AddRoomToBooking(bookingId,selectedRoom.RoomId,bookingDates[0],bookingDates[1],roomPrice);
                if(bonfire != 0)
                {
                    Console.WriteLine("🔥");
                    Helper.PauseToRead();
                    break;
                }
            }
        } 
    }
}
