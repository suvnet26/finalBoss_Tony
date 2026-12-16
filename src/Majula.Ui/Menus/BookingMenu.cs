using System.ComponentModel;
using System.Runtime.CompilerServices;
using HelperLib;
using Majula.Core.Models;
using Majula.Core.Services;
using Majula.Core.Enums;
using QR = Majula.Core.Models.QueryRecords;
using Majula.Ui.Presentation;
namespace Majula.Ui.Menus;

internal class BookingMenu
{
    private readonly BookingService _bookingService;
    private readonly GuestService _guestService;
    private readonly RoomService _roomService;
    private readonly GuestMenu _guestmenu;


    public BookingMenu(
        BookingService incomingBookingService,
        GuestService incomingGuestService,
        RoomService incomingRoomService,
        GuestMenu incomingGuestMenu)
    {
        _guestmenu = incomingGuestMenu;
        _bookingService = incomingBookingService;
        _guestService = incomingGuestService;
        _roomService = incomingRoomService;
    }


    internal void ShowBookingMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("================================");
            Console.WriteLine("      HOTEL MAJULA - BOKNINGAR");
            Console.WriteLine("================================");
            Console.WriteLine();
            Console.WriteLine("1. Skapa bokning");
            Console.WriteLine("2. Visa en Gästs bokningar");
            // Console.WriteLine("3. Ändra bokning");
            // Console.WriteLine("4. Avboka bokning");
            Console.WriteLine();
            Console.WriteLine("0. Tillbaka");
            Console.WriteLine("================================");
            Console.Write("Välj alternativ: ");

            ConsoleKeyInfo choice = Console.ReadKey(true);

            switch (choice.KeyChar)
            {
                case '1':
                    BookingFlow();
                    break;

                case '2':
                    Guest? selectedGuest = _guestmenu.SelectGuest();

                    if (selectedGuest != null)
                        ShowGuestBookingDetails(selectedGuest);

                    break;

                case '0':
                    return;

                default:
                    break;
            }
        }
    }


    private int SelectGuestForBooking()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Ny Bokning");
            //int guestId;
            Guest? selectedGuest;
            bool existingGuest = Helper.AskForYesOrNo("Har du varit gäst hos oss innan?");

            if (existingGuest == true)
            {
                selectedGuest = _guestmenu.SelectGuest();
            }
            else
            {
                Guest newGuest = GuestMenu.AddNewGuest();
                int newG = _guestService.AddGuest(newGuest);
                selectedGuest = _guestService.GetSingleGuest(newG);
            }

            if (selectedGuest != null)
            {
                GuestDisplay.Guest(selectedGuest);
                bool correct = Helper.AskForYesOrNo("Korrekt Gäst?");

                if (correct == true)
                    return selectedGuest.Id;
            }
        }
    }

    //Tuple som Output
    private (DateTime checkIn, DateTime checkOut) SelectBookingDates()
    {
        while (true)
        {
            DateTime checkIn = Helper.AskForDate("Ange: Checkin");

            bool validcheckInDate = _bookingService.IsDateTodayOrLater(checkIn);

            if (validcheckInDate == true)
            {
                while (true)
                {
                    DateTime checkOut = Helper.AskForDate("Ange: Checkout");
                    bool validCheckoutDate = _bookingService.ValidDateCheck(checkIn, checkOut);
                    if (validCheckoutDate == true)
                    {
                        int nightsBooked = _bookingService.NumberOfNights(checkIn, checkOut);
                        if (nightsBooked == 1)
                            Console.WriteLine($"Du har valt {nightsBooked} natt");
                        else
                            Console.WriteLine($"Du har valt {nightsBooked} nätter");
                        Helper.PauseToRead();
                        return (checkIn, checkOut);
                    }
                    else
                    {
                        Console.WriteLine("Vänligen välj ett datum som ligger");
                        Console.WriteLine($"minst 1 dag efter {checkIn:yyyy.MM.dd}");
                    }
                }
            }
            else
            {
                Console.WriteLine("Då har valt ett felaktigt datum!");
                Console.WriteLine($"Tidigaste CheckIn: {DateTime.Today:yyyy.MM.dd}");
            }

        }
    }

    private QR.FreeRooms? SelectRoom(DateTime checkIn, DateTime checkOut, DateTime orderDate)
    {
        Console.Clear();
        List<QR.FreeRooms> freeRooms = _roomService.GetFreeRoomsForPeriod(checkIn, checkOut, orderDate);
        RoomDisplay.FreeRooms(freeRooms, checkIn, checkOut, orderDate);
        int roomId = Helper.AskForIntInRange("Välj rum:", 0, freeRooms.Count);

        if (roomId != 0)
            return freeRooms[roomId - 1];
        else
            return null;

    }


    private decimal SelectRoomPrice(QR.FreeRooms selectedRoom)
    {
        decimal roomPrice = selectedRoom.ListPrice;
        bool acceptPrice = Helper.AskForYesOrNo($"Acceptera Pris: {selectedRoom.ListPrice}");
        bool validprice = _bookingService.CheckPrice(selectedRoom.ListPrice);

        if (validprice == false)
        {
            Console.WriteLine($"Kolla listpriset för rum nr: {selectedRoom.RoomNumber}");
            Console.WriteLine("Ring Lasse på IT");
        }

        else if (acceptPrice == true)
            return roomPrice;

        while (true)
        {
            roomPrice = Helper.AskForDecimal("Ange Nytt Pris:");
            bool checkPrice = _bookingService.CheckPrice(roomPrice);
            if (checkPrice == true)
                return roomPrice;
            else
            {
                Console.WriteLine($"Felaktigt pris: {roomPrice}");
                Console.WriteLine("Tillåtna priser: 0kr - 10 000kr");
            }
        }
    }


    internal void BookingFlow()
    {
        while (true)
        {
            Console.Clear();

            //Steg 1: Välj Datum för vistelse.
            (DateTime checkIn, DateTime checkOut) = SelectBookingDates();

            //Steg 2: Sätt Bokingsdatum.
            DateTime orderDate = DateTime.Today;

            //Steg 3: Välj ett ledigt rum för vistelsen.
            QR.FreeRooms? selectedRoom = SelectRoom(checkIn, checkOut, orderDate);
            if (selectedRoom == null)
            {
                Console.WriteLine("Inget rum valt!");
                bool newTry = Helper.AskForYesOrNo("Vill du börja om bokning?");
                if (newTry == true)
                    continue;
                else
                    break;
            }

            //Steg 4: Välj Gäst eller skapa en ny Gäst.
            int guestId = SelectGuestForBooking();
            Guest guest = _guestService.GetSingleGuest(guestId);

            //Steg 5: Sätt pris antigen genom acceptera ListPris eller sätt individuellt
            int numberOfNights = _bookingService.NumberOfNights(checkIn, checkOut);
            decimal roomPrice = SelectRoomPrice(selectedRoom);
            decimal totalCost = _bookingService.CalculateTotalCost(numberOfNights, roomPrice, guest.Member);


            //Steg 6: Lista all Info Bekräfta om det är korrekt 
            BookingDisplay.BookingSummary(guest, selectedRoom, checkIn, checkOut, orderDate, numberOfNights, roomPrice, totalCost);
            bool confirmBooking = Helper.AskForYesOrNo("Bekräfta bokningen?");

            //Steg 7: Om allt var OK så körs två querys mot dbn !
            if (confirmBooking == true)
            {
                try
                {
                    bool bonfireLit = _bookingService.CreateBookingWithRoom(
                                        guestId, orderDate, selectedRoom.RoomId,
                                        checkIn, checkOut, roomPrice);
                    if (bonfireLit == true)
                    {
                        Console.WriteLine("🔥");
                        Helper.PauseToRead();
                        break;
                    }
                }
                catch (Exception)
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("🛑 Bokning Misslyckad 🛑 ");
                    Console.WriteLine("Inget har sparats, pröva igen");
                    Console.WriteLine("Vid upprepade fel kontakta Lasse på IT");
                    Console.ResetColor();
                    Helper.PauseToRead();
                    break;
                }
            }

            //while loop här då för multiplarumsbokningar!!!
        }
    }

    internal int? SelectBooking(Guest guest)
    {
        Console.Clear();
        List<QR.GuestBooking> bookings = _bookingService.GetGuestBookings(guest.Id);
        if (bookings.Count == 0)
        {
            Console.WriteLine("Inga bokningar funna"!);
            Helper.PauseToRead();
            return null;
        }

        BookingDisplay.FoundBookings(bookings, guest);
        int selectedBooking = Helper.AskForIntInRange("Välj Bokning", 0, bookings.Count);
        selectedBooking--;
        if (selectedBooking == -1)
            return null;
        else
            return bookings[selectedBooking].BookingId;
    }


    internal bool CheckInRoom(Guest guest, QR.BookedRoom selectedRoom)
    {
        Console.Clear();
        int rTBId = selectedRoom.RTBId;

        bool isRoomUnoccupied = _bookingService.IsNotOccupied(selectedRoom.RoomNumber);

        if (isRoomUnoccupied == true)
        {
            //Kolla om rummet status
            BookingStatus currentStatus = (BookingStatus)selectedRoom.StatusId;
            BookingStatus checkIn = BookingStatus.CheckedIn;
            bool checkedIn = _bookingService.CanChangeStatus(currentStatus, checkIn);
            if (checkedIn == true)
            {
                //Kontroll för att checkin på rätt dag !!
                bool checkInDate = Helper.AskForYesOrNo($"Checkin Datum Bokat: {selectedRoom.BookedCheckIn:yyyy-MM-dd}");
                if (checkInDate == true)
                {
                    BookingDisplay.CheckInSummary(guest, selectedRoom);
                    int check = _bookingService.CheckInRoom(rTBId, selectedRoom.BookedCheckIn, (int)checkIn);
                    if (check == 1)
                        return true;
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nIncheckning nekad!");
                        Console.WriteLine("Kontrollera rummets aktuella bokningsstatus.");
                        Console.ResetColor();
                        Helper.PauseToRead();
                        return false;
                    }
                }
                else
                    return false;
            }
            else
                return false;
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nINCHECKNING NEKAD");
            Console.WriteLine(new string('-', 45));
            Console.WriteLine($"Rum {selectedRoom.RoomNumber} har redan en incheckad gäst.");
            Console.WriteLine("Checka ut föregående gäst innan du fortsätter.");
            Console.ResetColor();
            Helper.PauseToRead();
            return false;
        }
    }


    internal QR.BookedRoom? SelectBookedRoom(int bookingId)
    {
        Console.Clear();
        List<QR.BookedRoom> rooms = _bookingService.GetBookedRooms(bookingId);

        BookingDisplay.BookedRooms(rooms);
        int selectedRoom = Helper.AskForIntInRange("Välj Rum För Incheckning:", 0, rooms.Count);
        selectedRoom--;
        if (selectedRoom == -1)
            return null;
        else
            return rooms[selectedRoom];
    }


    internal void MakeReview(QR.CheckedInRoom room)
    {
        while (true)
        {
            string reviewStr = Helper.AskForNonEmptyString("Vad vill du säga om dit besök hos oss?");
            int reviewRating = Helper.AskForIntInRange("Betyg 1-5", 1, 5);
            Console.WriteLine($"Du har skrivit: {reviewStr}\nDitt satta Betyg: {reviewRating}");
            bool correcReview = Helper.AskForYesOrNo("Är du nöj med ditt svar?");
            if (correcReview == true)
            {
                bool reviewMade = _bookingService.LeaveReview(room, reviewStr, reviewRating);
                if (reviewMade == true)
                {
                    Console.WriteLine("Tack !");
                    Helper.PauseToRead();
                    break;
                }
            }
        }
    }

    private void ShowGuestBookingDetails(Guest selectedGuest)
    {
        int guestId = selectedGuest.Id;
        List<QR.GuestBooking> bookings = _bookingService.GetGuestAllBookings(guestId);
        BookingDisplay.FoundBookings(bookings, selectedGuest);
        int selectedBooking = Helper.AskForIntInRange("Välj Bokning", 0, bookings.Count);
        if (selectedBooking == 0)
            return;
        List<QR.BookedRoom> rooms = _bookingService.GetBookedRooms(bookings[selectedBooking - 1].BookingId);
        BookingDisplay.BookedRooms(rooms);
        Helper.PauseToRead();
    }

    internal bool PresentReceipt(QR.CheckedInRoom room, bool paid)
    {
        Console.Clear();
        int nights = _bookingService.NumberOfNights(room.BookedCheckIn, room.BookedCheckout);
        decimal totalCost = _bookingService.CalculateTotalCost(nights, room.PricePerNight, room.Member);
        BookingDisplay.Receipt(room, nights, totalCost, paid);
        bool reviewBool = Helper.AskForYesOrNo("Vill du lämna en Recension för din vistelse");
        return reviewBool;
    }

}
