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
                //Välj Gäst..
                Console.WriteLine("Checka In Gäst");
                Guest selectedGuest = _guestMenu.SearchAndSelectGuest();
                if (selectedGuest.Id == null)
                    return;

                //Använd gästen id för att söka dess bokningar
                int guestId = selectedGuest.Id;
                int? selectedBooking = _bookingMenu.SelectBookingIdForGuest(guestId);
                if (selectedBooking == null)
                    return;
                
                QueryRecords.SingleRoomsInRoomToBooking? selectedRoom = 
                _bookingMenu.SelectSingleRoomInRTB(selectedBooking.Value);

                int rTBId = selectedRoom.RTBId;
                BookingStatus currentStatus = (BookingStatus)selectedRoom.StatusId;
                BookingStatus checkIn = BookingStatus.CheckedIn;
                bool checkedIn = _bookingService.IsStatusValidToChange(currentStatus,checkIn);
                if (checkedIn == true)
                {
                    //Kontroll för att checkin på rätt dag
                    bool checkInDate = Helper.AskForYesOrNo($"Checkin Datum Bokat: {selectedRoom.BookedCheckIn:YYYY-MM-dd}");
                    if(checkInDate == true)
                        {   
                            DisplayCheckInSummary(selectedGuest,selectedRoom);
                            int check = _bookingService.CheckInSingleRoom(rTBId,selectedRoom.BookedCheckIn,(int)checkIn);
                            if (check == 1)
                                Console.WriteLine("🔥");
                        }
                }
                
               
                Helper.PauseToRead();
                break;
            
            case '4':
                Console.WriteLine("Checka Ut Gäst");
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

    private void DisplayCheckInSummary(
    Guest guest,
        QueryRecords.SingleRoomsInRoomToBooking room)
    {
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
}
