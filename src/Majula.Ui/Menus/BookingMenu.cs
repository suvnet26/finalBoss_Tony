using System.ComponentModel;
using System.Runtime.CompilerServices;
using HelperLib;
using Majula.Core.Models;
using Majula.Core.Services;
using Majula.Core.Enums;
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

    private (DateTime checkIn, DateTime checkOut)SelectBookingDates()
    {
        while (true)
        {
            DateTime checkIn = Helper.AskForDate("Ange: InCheckningsDatum");
            DateTime checkOut = Helper.AskForDate("Ange: UtCheckningsDatum");
              
            bool validDate = _bookingService.ValidDateCheck(checkIn,checkOut);
            if (validDate == true)
            {
                int nightsBooked = _bookingService.NumberOfNights(checkIn,checkOut);
                Console.WriteLine($"Du har valt {nightsBooked} nätter");
                Helper.PauseToRead();
                return (checkIn,checkOut);
            }  
            else
                Console.WriteLine("datum stämmer ej");
        } 
    }

    private QueryRecords.FreeRooms SelectRoom(DateTime checkIn, DateTime checkOut)
    {
        while (true)
        {
            List<QueryRecords.FreeRooms> freeRooms = _roomService.GetFreeRoomsForPeriod(checkIn,checkOut);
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
            (DateTime checkIn, DateTime checkOut) = SelectBookingDates();

            //Steg 3: Välj ett ledigt rum för vistelsen.
            QueryRecords.FreeRooms selectedRoom = SelectRoom(checkIn, checkOut);
            int numberOfNights = _bookingService.NumberOfNights(checkIn,checkOut);

            //Steg 4: Ange Bokingsdatum.
            DateTime orderDate = Helper.AskForDate("Ange BokningsDatum:");
            
            //Steg 5: Sätt pris antigen genom acceptera ListPris eller sätt individuellt
            decimal roomPrice = SelectRoomPrice(selectedRoom);
            decimal totalCost = _bookingService.CalculateTotalCost(numberOfNights,roomPrice);

            //Steg 6: Lista all Info Bekräfta om det är korrekt 
            DisplayBookingSummary(guest,selectedRoom,checkIn,checkOut,orderDate,numberOfNights,roomPrice,totalCost);
            bool confirmBooking = Helper.AskForYesOrNo("Bekräfta bokningen?");

            //Steg 7: Om allt var OK så körs två querys mot dbn !
            if (confirmBooking == true)
            {
                int bookingId = _bookingService.MakeBookingOnDb(guestId,orderDate);
                int bonfire = _bookingService.AddRoomToBooking(bookingId,selectedRoom.RoomId,checkIn,checkOut,roomPrice);
                if(bonfire != 0)
                {
                    Console.WriteLine("🔥");
                    Helper.PauseToRead();
                    break;
                }
            }
        } 
    }

    public int? SelectBooking(Guest guest)
    {
       
        List<QueryRecords.GuestBooking> bookings = _bookingService.GetGuestBookings(guest.Id);
        if(bookings.Count == 0)
        {
            Console.WriteLine("Inga bokningar funna"!);
            Helper.PauseToRead();
            return null;
        }
        
        DisplayFoundBookings(bookings,guest);
        int selectedBooking = Helper.AskForIntInRange("Välj Bokning",0,bookings.Count);
        selectedBooking--;
        if(selectedBooking == -1)
            return null;
        else
            return bookings[selectedBooking].BookingId;  
    }

    public bool CheckInRoom(Guest guest, QueryRecords.BookedRoom selectedRoom)
    {
        int rTBId = selectedRoom.RTBId;
        BookingStatus currentStatus = (BookingStatus)selectedRoom.StatusId;
        BookingStatus checkIn = BookingStatus.CheckedIn;
        bool checkedIn = _bookingService.CanChangeStatus(currentStatus,checkIn);
        if (checkedIn == true)
        {
            //Kontroll för att checkin på rätt dag !!
            bool checkInDate = Helper.AskForYesOrNo($"Checkin Datum Bokat: {selectedRoom.BookedCheckIn:yyyy-MM-dd}");
            if(checkInDate == true)
                {   
                    DisplayCheckInSummary(guest,selectedRoom);
                    int check = _bookingService.CheckInRoom(rTBId,selectedRoom.BookedCheckIn,(int)checkIn);
                    if (check == 1)
                        return true;
                    else
                        return false;
                }
            else
                return false;
        }
        else
            return false;
    }
    public QueryRecords.BookedRoom? SelectBookedRoom(int bookingId)
    {
        List<QueryRecords.BookedRoom> rooms = _bookingService.GetBookedRooms(bookingId);

        DisplayBookedRooms(rooms);
        int selectedRoom = Helper.AskForIntInRange("Välj Rum För Incheckning:",0,rooms.Count);
        selectedRoom--;
        if(selectedRoom == -1)
            return null;
        else
            return rooms[selectedRoom];
    }

    private void DisplayFoundBookings(List<QueryRecords.GuestBooking> bookings,Guest guest)

    {
        Console.Clear();
        Console.WriteLine("\n====== GÄSTENS BOKNINGAR ======");
        Console.WriteLine($"Gäst: {guest.FName} {guest.LName}");
        Console.WriteLine($"Antal bokningar: {bookings.Count}\n");

        for (int i = 0; i < bookings.Count; i++)
        {
            var booking = bookings[i];

            Console.WriteLine(
                $"[{i + 1}] Bokning: {booking.BookingId} | " +
                $"Antal rum: {booking.BokadeRum} | " +
                $"Ankomst: {booking.FirstCheckIn:yyyy-MM-dd}");
        }

        Console.WriteLine("\n[0] Avbryt");
        Console.WriteLine("==============================");
    }

    private void DisplayBookedRooms(
    List<QueryRecords.BookedRoom> rooms)

    {
        Console.WriteLine("\n====== BOKADE RUM ======");
        Console.WriteLine($"Antal rum: {rooms.Count}\n");

        for (int i = 0; i < rooms.Count; i++)
        {
            var room = rooms[i];

            Console.WriteLine($"[{i + 1}] Rum {room.RoomNumber}");
            Console.WriteLine($"    {room.Description}");
            Console.WriteLine($"    Status: {room.Status}");
            Console.WriteLine($"    Ankomst: {room.BookedCheckIn:yyyy-MM-dd}");
            Console.WriteLine($"    Avresa:  {room.BookedCheckout:yyyy-MM-dd}");
            Console.WriteLine($"    Pris:    {room.PricePerNight:F2} kr/natt");
            Console.WriteLine();
        }

        Console.WriteLine("[0] Avbryt");
        Console.WriteLine("========================");
    }

    private void DisplayCheckInSummary(
    Guest guest,
        QueryRecords.BookedRoom room)


    {
        Console.Clear();
        Console.WriteLine("\n================================");
        Console.WriteLine("         HOTEL MAJULA");
        Console.WriteLine("       BEKRÄFTA INCHECKNING");
        Console.WriteLine("================================");
        Console.WriteLine($"Gäst:     {guest.FName} {guest.LName}");
        Console.WriteLine($"Rum:      {room.RoomNumber}");
        Console.WriteLine($"Rumstyp:  {room.Description}");
        Console.WriteLine($"Ankomst:  {room.BookedCheckIn:yyyy-MM-dd}");
        Console.WriteLine($"Avresa:   {room.BookedCheckout:yyyy-MM-dd}");
        Console.WriteLine($"Pris:     {room.PricePerNight:F2} kr/natt");
        Console.WriteLine("--------------------------------");
        Console.WriteLine($"Nuvarande status: {room.Status}");
        Console.WriteLine("Ny status:        CheckedIn");
        Console.WriteLine("================================");
    }

    internal void DisplayCheckedInRooms(List<QueryRecords.CheckedInRoom> rooms)

    {
        Console.WriteLine("\n====== INCHECKADE RUM ======");
        Console.WriteLine($"Antal incheckade rum: {rooms.Count}\n");

        for (int i = 0; i < rooms.Count; i++)
        {
            var room = rooms[i];

            Console.WriteLine($"[{i + 1}] Rum {room.RoomNumber}");
            Console.WriteLine($"    Gäst:    {room.FName} {room.LName}");
            Console.WriteLine($"    Bokning: #{room.BookingId}");
            Console.WriteLine($"    Ankomst: {room.ActualCheckIn:yyyy-MM-dd}");
            Console.WriteLine($"    Avresa:  {room.BookedCheckout:yyyy-MM-dd}");
            Console.WriteLine($"    Pris:    {room.PricePerNight:F2} kr/natt");
            Console.WriteLine();
        }

        Console.WriteLine("[0] Avbryt");
        Console.WriteLine("============================");
    }

    internal void DisplayCheckOutSummary(QueryRecords.CheckedInRoom room)

    {
        Console.Clear();
        Console.WriteLine("\n================================");
        Console.WriteLine("         HOTEL MAJULA");
        Console.WriteLine("       BEKRÄFTA UTCHECKNING");
        Console.WriteLine("================================");
        Console.WriteLine($"Gäst:     {room.FName} {room.LName}");
        Console.WriteLine($"Bokning:  #{room.BookingId}");
        Console.WriteLine($"Rum:      {room.RoomNumber}");
        Console.WriteLine("--------------------------------");
        Console.WriteLine($"Incheckad:     {room.ActualCheckIn:yyyy-MM-dd}");
        Console.WriteLine($"Bokad avresa:  {room.BookedCheckout:yyyy-MM-dd}");
        Console.WriteLine($"Pris/natt:     {room.PricePerNight:F2} kr");
        Console.WriteLine("--------------------------------");
        Console.WriteLine("Nuvarande status: CheckedIn");
        Console.WriteLine("Ny status:        CheckedOut");
        Console.WriteLine("================================");
    }

    internal void MakeReview(QueryRecords.CheckedInRoom room)
    {
        while (true)
        {
            string reviewStr = Helper.AskForNonEmptyString("Vad vill du säga om dit besök hos oss?");
            int reviewRating = Helper.AskForIntInRange("Betyg 1-5",1,5);
            Console.WriteLine($"Du har skrivit: {reviewStr}\nDitt satta Betyg: {reviewRating}");
            bool correcReview = Helper.AskForYesOrNo("Är du nöj med ditt svar?");
            if ( correcReview == true)
            {
                bool reviewMade = _bookingService.LeaveReview(room, reviewStr, reviewRating);
                if(reviewMade == true)
                {
                    Console.WriteLine("Tack !");
                    Helper.PauseToRead();
                    break;
                }
            }
        }
    }

    internal bool PresentReceipt(QueryRecords.CheckedInRoom room)
    {
        int nights = _bookingService.NumberOfNights(room.BookedCheckIn, room.BookedCheckout);
        decimal totalCost = _bookingService.CalculateTotalCost(nights,room.PricePerNight);
        DisplayReceipt(room,nights,totalCost);
        bool reviewBool = Helper.AskForYesOrNo("Vill du lämna en Recension för din vistelse");
        return reviewBool;
    }

    private void DisplayReceipt(QueryRecords.CheckedInRoom room, int nights, decimal totalPrice)
    {
        Console.Clear();
        Console.WriteLine("\n========================================");
        Console.WriteLine("              HOTEL MAJULA");
        Console.WriteLine("                 KVITTO");
        Console.WriteLine("========================================");
        Console.WriteLine($"Bokningsnummer:  {room.BookingId}");
        Console.WriteLine($"Gäst:            {room.FName} {room.LName}");
        Console.WriteLine($"Rum:             {room.RoomNumber}");
        Console.WriteLine("----------------------------------------");
        Console.WriteLine($"Incheckning:     {room.ActualCheckIn:yyyy-MM-dd}");
        Console.WriteLine($"Utcheckning:     {room.BookedCheckout:yyyy-MM-dd}");
        Console.WriteLine($"Antal nätter:    {nights}");
        Console.WriteLine($"Pris per natt:   {room.PricePerNight:F2} kr");
        Console.WriteLine("----------------------------------------");
        Console.WriteLine($"TOTALT:          {totalPrice:F2} kr");
        Console.WriteLine("========================================");
        Console.WriteLine("       Tack för ditt besök hos oss!");
        Console.WriteLine("          Varmt välkommen åter!");
        Console.WriteLine("========================================");
    }
}
