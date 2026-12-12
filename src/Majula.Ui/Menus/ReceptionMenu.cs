using HelperLib;
using Majula.Core.Models;
using Majula.Core.Services;
using Majula.Core.Enums;
using QR = Majula.Core.Models.QueryRecords;
using Majula.Ui.Presentation;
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
            
            Console.WriteLine("=====================================");
            Console.WriteLine("       HOTEL MAJULA - RECEPTION");
            Console.WriteLine("=====================================");

            DisplayRating();

            DisplayRandomReview();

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
                var freeRooms = _roomMeny.ShowFreeRooms();
                RoomDisplay.DisplayFreeRooms(freeRooms.rooms,freeRooms.checkIn,freeRooms.checkOut,freeRooms.checkIn);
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
        QR.BookedRoom? selectedRoom = 
        _bookingMenu.SelectBookedRoom(selectedBooking.Value);
        if(selectedRoom ==null)
            return;

        bool checkIn = _bookingMenu.CheckInRoom(selectedGuest,selectedRoom);
        if (checkIn == true)
            Console.WriteLine($"Välkommen {selectedGuest.FName}\n");
    }

    private void CheckOutFlow()
    {
        QR.CheckedInRoom? room = SelectRoomForCheckOut();
        if ( room == null)
            return;
        else
        {
            bool validCheck = _bookingService.CanChangeStatus((BookingStatus)room.StatusId, BookingStatus.CheckedOut);
            if (validCheck == true)
            {
                bool checkedOut = _bookingService.CheckoutRoom(room);
                if (checkedOut == true)
                {
                    bool reviewBool = _bookingMenu.PresentReceipt(room);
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
            List<QR.CheckedInRoom> rooms = _bookingService.GetCheckedInRooms();
            BookingDisplay.DisplayCheckedInRooms(rooms);
            int selectedRoom = Helper.AskForIntInRange("Välj rum att Checka Ut[]",0,rooms.Count);
            if (selectedRoom == 0)
                return null;
            else
            {
                BookingDisplay.DisplayCheckOutSummary(rooms[selectedRoom-1]);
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

    private void DisplayRandomReview()

    {
        int randomNr;
        List<QR.Review> reviews = _bookingService.GetLatestReviews();
        if(reviews.Count == 0)
            Console.WriteLine("Inga recensioner funna :( ");
        else
        {
            randomNr = Helper.RandomNumber(0,reviews.Count-1);
             QR.Review review = reviews[randomNr];

            Console.WriteLine("=====================================");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("            RÖSTER FRÅN VÅRA GÄSTER");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($" {new string('★', review.Rating)}{new string('☆', 5 - review.Rating)}");
            Console.ResetColor();

            Console.WriteLine($" \"{review.Comment}\"");

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($" - {review.FName} {review.LName}");
            Console.WriteLine($"   {review.ReviewDate:yyyy-MM-dd}");
            Console.ResetColor();

            Console.WriteLine("=====================================");  
        }       
    }

    private void DisplayRating()
    {
        decimal avgRating = _bookingService.GetRatingScore();
        Console.ForegroundColor = ConsoleColor.Yellow;
        if (avgRating == 0)
            Console.WriteLine("       Inga recensioner ännu");
        else
            Console.WriteLine($"       ★ Gästbetyg: {avgRating:0.0} / 5");
        Console.ResetColor();
    }

}
