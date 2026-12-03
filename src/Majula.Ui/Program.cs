
using HelperLib;
using Majula.Ui.Menus;
using Majula.Infrastructure.Repositories;
using Majula.Core.Services;
using Majula.Core.Interfaces;

//Kontraktet                    = Val av implementation 
IGuestRepository guestRepository = new GuestRepository();
GuestService guestService = new(guestRepository);
GuestMenu guestMenu = new(guestService);

IRoomRepository roomRepository = new RoomRepository();
RoomService roomService = new(roomRepository);
RoomMenu roomMenu = new(roomService);

IBookingRepository bookingRepository = new BookingRepository();
BookingService bookingService =new(bookingRepository);
BookingMenu bookingMenu = new(bookingService,guestService,roomService);

while (true)
{
    ReceptionMeny.ShowReceptionMeny();
    
    ConsoleKeyInfo choice  = Console.ReadKey(true);

        switch (choice.KeyChar)
        {
        case '1':
             //Ny Kund eller Existerande kund
            //Ny kund följer
            break;

        case '2':
            bookingMenu.ShowBookingMenu();
            break;
        
         case '3':
            Console.WriteLine("Checka In Gäst");
            break;
        
         case '4':
            Console.WriteLine("Checka Ut Gäst");
            break;
        
         case '5':
            Console.WriteLine("Visa Lediga Rum");
            break;

        case '6':
            guestMenu.ShowGuestMenu();
            break;
        case '7':
            roomMenu.ShowRoomMenu();
            break;

        default:
            break;
        }

    Helper.PauseToRead();

}