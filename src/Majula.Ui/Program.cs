
using HelperLib;
using Majula.Ui.Menus;
using Majula.Infrastructure.Repositories;
using Majula.Core.Services;

GuestRepository guestRepository = new();
GuestService customerService = new(guestRepository);
GuestMenu guestMenu = new(customerService);

RoomRepository roomRepository = new();
RoomService roomService = new(roomRepository);
RoomMenu roomMenu = new(roomService);

while (true)
{
    ReceptionMeny.ShowReceptionMeny();
    
    int choiceMeny = Helper.AskForIntInRange("Val:",0,7);

    if (choiceMeny == 1)
    {
        //Ny Kund eller Existerande kund
        //Ny kund följer
    }
    
    else if(choiceMeny == 2)
    {
        BookingMenu.ShowBookingMenu();
    }
        
    else if(choiceMeny == 3)
    {
        Console.WriteLine("Checka In Gäst");
    }
        
    else if(choiceMeny == 4)
    {
        Console.WriteLine("Checka Ut Gäst");
    }
        
    else if(choiceMeny == 5)
    {
        Console.WriteLine("Visa Lediga Rum");
    }
        
    else if(choiceMeny == 6)
    {
        guestMenu.ShowGuestMenu();
    }
        
    else if(choiceMeny == 7)
    {
        roomMenu.ShowRoomMenu();
    }
        
    else
        continue;

    Helper.PauseToRead();

}