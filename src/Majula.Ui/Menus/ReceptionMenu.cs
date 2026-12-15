using HelperLib;
using Majula.Core.Models;
using Majula.Core.Services;
using Majula.Core.Enums;
using QR = Majula.Core.Models.QueryRecords;
using Majula.Ui.Presentation;
namespace Majula.Ui.Menus;


internal class ReceptionMeny
{
    private readonly BookingMenu _bookingMenu;
    private readonly GuestMenu _guestMenu;
    private readonly RoomMenu _roomMeny;
    private readonly BookingService _bookingService;

    internal ReceptionMeny(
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

    internal void ShowReceptionMeny()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("       HOTEL MAJULA - RECEPTION");
            Console.WriteLine("=====================================");

            QR.DashBoardInfo freshInfo = _bookingService.DashBoardInfo();
            decimal avgRating = freshInfo.AverageRating;
            int freeR = freshInfo.FreeRooms;
            int excpectedCheckIns = freshInfo.ExcpectedCheckIns;
            ReceptionDisplay.Rating(avgRating, freeR, excpectedCheckIns);

            List<QR.Review> reviews = freshInfo.Reviews;
            ReceptionDisplay.RandomReview(reviews);

            Console.WriteLine("=====================================");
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
            Console.WriteLine("=====================================");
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
                    CheckOutFlow();
                    Helper.PauseToRead();
                    break;

                case '5':
                    var freeRooms = _roomMeny.SelectPeriod();
                    RoomDisplay.FreeRooms(freeRooms.rooms, freeRooms.checkIn, freeRooms.checkOut, freeRooms.checkIn);
                    Helper.PauseToRead();
                    break;

                case '6':
                    _guestMenu.ShowGuestMenu();
                    break;
                case '7':
                    _roomMeny.ShowRoomMenu();
                    break;

                case '0':
                    return;

                default:
                    break;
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
        QR.BookedRoom? selectedRoom =
        _bookingMenu.SelectBookedRoom(selectedBooking.Value);
        if (selectedRoom == null)
            return;

        bool checkIn = _bookingMenu.CheckInRoom(selectedGuest, selectedRoom);
        if (checkIn == true)
            ReceptionDisplay.CheckInConfirmation(selectedGuest.FName, selectedRoom.BookedCheckout);
    }

    private void CheckOutFlow()
    {
        Console.Clear();
        QR.CheckedInRoom? room = SelectRoomForCheckOut();
        if (room == null)
            return;
        else
        {
            bool validCheck = _bookingService.CanChangeStatus((BookingStatus)room.StatusId, BookingStatus.CheckedOut);
            if (validCheck == true)
            {
                bool paid = Helper.AskForYesOrNo("Rummet Betalt?");

                bool checkedOut = _bookingService.CheckoutRoom(room, paid);
                if (checkedOut == true)
                {
                    bool reviewBool = _bookingMenu.PresentReceipt(room, paid);
                    if (reviewBool == true)
                        _bookingMenu.MakeReview(room);
                }
                else
                    Console.WriteLine("Rummet kunde ej checkas ut, kontakta IT-Supporten 🚧");
            }
            else
                Console.WriteLine($"Det gick ej att checka ut {(BookingStatus)room.StatusId}");
        }
    }

    private QR.CheckedInRoom? SelectRoomForCheckOut()
    {
        while (true)
        {
            Console.Clear();
            List<QR.CheckedInRoom> rooms = _bookingService.GetCheckedInRooms();
            BookingDisplay.CheckedInRooms(rooms);
            int selectedRoom = Helper.AskForIntInRange("Välj rum att Checka Ut[]", 0, rooms.Count);
            if (selectedRoom == 0)
                return null;
            else
            {
                BookingDisplay.CheckOutSummary(rooms[selectedRoom - 1]);
                bool correctRoom = Helper.AskForYesOrNo("Korrekt rum ?");
                if (correctRoom == true)
                {
                    bool checkOutDate = Helper.AskForYesOrNo($"Datum för CheckOut: {rooms[selectedRoom - 1].BookedCheckout:yyyy-MM-dd}");
                    if (checkOutDate == true)
                    {
                        return rooms[selectedRoom - 1];
                    }
                }
            }
        }
    }


}
