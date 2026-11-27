
using System.Security.Cryptography.X509Certificates;
using HelperLib;
using Majula.Core;
using Majula.Ui.Menus;
using MySqlConnector.Logging;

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
        CustomerMenu.ShowCustomerMenu();
    }
        
    else if(choiceMeny == 7)
    {
        RoomMenu.ShowRoomMenu();
    }
        
    else
        continue;

    Helper.PauseToRead();

}