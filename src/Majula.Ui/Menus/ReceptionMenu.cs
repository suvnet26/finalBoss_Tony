using HelperLib;
using Majula.Core.Models;
using Majula.Core.Services;
using Majula.Core.Enums;
namespace Majula.Ui.Menus;


public class ReceptionMeny
{
    private readonly BookingMenu    _bookingMenu;
    private readonly GuestMenu      _guestMenu;
    private readonly RoomMenu       _roomMeny;
    private readonly BookingService    _bookingService;

    public ReceptionMeny(
        BookingMenu incomingBookingMenu,
        GuestMenu incomingGuestMenu,
        RoomMenu incomingRoomMenu,
        BookingService incomingBookingService)

    {
        _bookingMenu = incomingBookingMenu;
        _guestMenu = incomingGuestMenu;
        _roomMeny = incomingRoomMenu;
        _bookingService = incomingBookingService;
    }

    public void ShowReceptionMeny()
    {
        while (true)
        {
            Console.Clear();

            Console.WriteLine("================================");
            Console.WriteLine("       HOTEL MAJULA - RECEPTION");
            Console.WriteLine("================================");
            Console.WriteLine();
            Console.WriteLine("1. Skapa bokning");
            Console.WriteLine("2. Hantera bokningar");
            Console.WriteLine("3. Checka in gäst");
            Console.WriteLine("4. Checka ut gäst");
            Console.WriteLine("5. Visa lediga rum");
            Console.WriteLine("6. Hantera gäster");
            Console.WriteLine("7. Hantera rum");
            Console.WriteLine();
            Console.WriteLine("0. Avsluta");
            Console.WriteLine("================================");
            Console.Write("Välj alternativ: ");
        
            ConsoleKeyInfo choice = Console.ReadKey(true);
            switch (choice.KeyChar)
            {
            case '1':
                _bookingMenu.BookingFlow();
                break;

            case '2':
                _bookingMenu.ShowBookingMenu();
                break;
            
            case '3':
                CheckInFlow();
                Helper.PauseToRead();
                break;
            
            case '4':
                QueryRecords.CheckedInRoom? room = SelectRoomForCheckOut();
                if ( room == null)
                    break;
                    else
                    {
                        bool validCheck = _bookingService.CanChangeStatus((BookingStatus)room.StatusId, BookingStatus.CheckedOut);
                        if (validCheck == true)
                        {
                            bool checkedOut = _bookingService.CheckoutRoom(room);
                            if (checkedOut == true)
                            {
                                int nights = _bookingService.NumberOfNights(room.BookedCheckIn, room.BookedCheckout);
                                decimal totalCost = _bookingService.CalculateTotalCost(nights,room.PricePerNight);
                                DisplayReceipt(room,nights,totalCost);
                                bool reviewBool = Helper.AskForYesOrNo("Vill du lämna en Recension för din vistelse");
                                if (reviewBool == false)
                                    Helper.PauseToRead();
                                else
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
                                            Console.WriteLine("Tack !");
                                            Helper.PauseToRead();
                                            break;
                                        }
                                    }
                                }
                            }
                        }
                    }
                
                
                break;
            
            case '5':
                List<QueryRecords.FreeRooms> freeRooms = _roomMeny.ShowFreeRooms();
                RoomMenu.DisplayFreeRooms(freeRooms);
                Helper.PauseToRead();
                break;

            case '6':
                _guestMenu.ShowGuestMenu();
                break;
            case '7':
                _roomMeny.ShowRoomMenu();
                break;

            case '0':
                break;

            default:
                return;
            }
        }  
    }

    private void CheckInFlow()

    {
        //Välj Gäst..
        Console.WriteLine("Checka In Gäst");
        Guest? selectedGuest = _guestMenu.SelectGuest();
        if (selectedGuest == null)
            return;

        //Använd gästen id för att söka dess bokningar
        //int guestId = selectedGuest.Id;
        int? selectedBooking = _bookingMenu.SelectBooking(selectedGuest);
        if (selectedBooking == null)
            return;
        
        //Välj rum för att checka in här visas en meny med alla rum 
        //som tillhör bokningen
        QueryRecords.BookedRoom? selectedRoom = 
        _bookingMenu.SelectBookedRoom(selectedBooking.Value);
        if(selectedRoom ==null)
            return;

        bool checkIn = _bookingMenu.CheckInRoom(selectedGuest,selectedRoom);
        if (checkIn == true)
            Console.WriteLine($"Välkommen {selectedGuest.FName}\n");
        
    }

    private QueryRecords.CheckedInRoom? SelectRoomForCheckOut()
    {
        while (true)
        {
            List<QueryRecords.CheckedInRoom> rooms = _bookingService.GetCheckedInRooms();
            _bookingMenu.DisplayCheckedInRooms(rooms);
            int selectedRoom = Helper.AskForIntInRange("Välj rum att Checka Ut[]",0,rooms.Count);
            if (selectedRoom == 0)
                return null;
            else
            {
                _bookingMenu.DisplayCheckOutSummary(rooms[selectedRoom-1]);
                bool correctRoom = Helper.AskForYesOrNo("Korrekt rum ?");
                if( correctRoom == true)
                {
                    bool checkOutDate = Helper.AskForYesOrNo($"Datum för CheckOut: {rooms[selectedRoom-1].BookedCheckout:yyyy-MM-dd}");
                    if (checkOutDate == true)
                    {
                        return rooms[selectedRoom-1];
                    }
                }
            }                
        }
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
