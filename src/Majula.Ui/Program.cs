
using HelperLib;
using Majula.Ui.Menus;
using MySqlConnector.Logging;

while (true)
{
    MainMenu.ShowReceptionMeny();

    int choiceMeny = Helper.AskForIntInRange("Val:",0,7);

    if (choiceMeny == 1)
    {
        Console.WriteLine("Här skall det gå direkt till en bokning");
    }
    
    else if(choiceMeny == 2)
    {
        MainMenu.ShowBookingMenu();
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
        MainMenu.ShowCustomerMenu();
    }
        
    else if(choiceMeny == 7)
    {
        MainMenu.ShowRoomMenu();
    }
        
    else
        continue;

    Helper.PauseToRead();

}