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

    private void CheckInFlow()
    {
        //Välj Gäst..
        Console.WriteLine("Checka In Gäst");
        Guest? selectedGuest = _guestMenu.SelectGuest();
        if (selectedGuest == null)
            return;

        //Använd gästen id för att söka dess bokningar
        int guestId = selectedGuest.Id;
        int? selectedBooking = _bookingMenu.SelectBooking(guestId);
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
            Console.WriteLine($"Välkommen {selectedGuest.FName}");
        
    }
}
