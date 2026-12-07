using System;
using HelperLib;
using Majula.Core.Models;
namespace Majula.Ui;

public class GuestDisplay
{
    internal static void DisplayCustomers(List<Guest> guests)
    {
         Console.Clear();
            Console.WriteLine("==============================================================");
            Console.WriteLine("                  HOTEL MAJULA - GÄSTREGISTER");
            Console.WriteLine("==============================================================");
            Console.WriteLine();

            Console.WriteLine($"{"ID",-5} {"Förnamn",-15} {"Efternamn",-20} {"Hemort",-15} {"Medlem",-8}");
            Console.WriteLine(new string('-', 67));

            foreach (var guest in guests)
            {
                Console.WriteLine(
                    $"{guest.Id,-5} " +
                    $"{guest.FName,-15} " +
                    $"{guest.LName,-20} " +
                    $"{guest.Home,-15} " +
                    $"{(guest.Member ? "Ja" : "Nej"),-8}");
            }

            Console.WriteLine(new string('-', 67));
            Console.WriteLine($"Totalt antal registrerade kunder: {guests.Count}");
            Console.WriteLine();
            Helper.PauseToRead();
    }


    internal static void DisplayGuest(Guest guest)
    {
        Console.Clear();
        Console.WriteLine("============================================================");
        Console.WriteLine("                  HOTEL MAJULA - GÄSTINFORMATION");
        Console.WriteLine("============================================================");

        Console.WriteLine($"{"Gäst-ID:",-18} {guest.Id}");
        Console.WriteLine($"{"Förnamn:",-18} {guest.FName}");
        Console.WriteLine($"{"Efternamn:",-18} {guest.LName}");
        Console.WriteLine($"{"Adress:",-18} {guest.Adress}");
        Console.WriteLine($"{"Ort:",-18} {guest.Home}");
        Console.WriteLine($"{"E-post:",-18} {guest.Email}");
        Console.WriteLine($"{"Telefon:",-18} {guest.Phone}");

        Console.Write($"{"Medlemskap:",-18} ");

        if (guest.Member)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Medlem");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Ej medlem");
        }

        Console.ResetColor();
        Console.WriteLine("------------------------------------------------------------");
    }


    internal static void DisplayFoundGuests(List<Guest> foundGuests)

    {
        Console.WriteLine("\n====== SÖKRESULTAT ======");
        Console.WriteLine($"Antal gäster: {foundGuests.Count}\n");

        for (int i = 0; i < foundGuests.Count; i++)
        {
            Guest guest = foundGuests[i];

            Console.WriteLine(
                $"[{i + 1}] {guest.FName} {guest.LName} | {guest.Phone}");
        }

        Console.WriteLine("\n[0] Avbryt");
        Console.WriteLine("========================");
    }

}
