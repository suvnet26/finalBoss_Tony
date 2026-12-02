using System;

namespace HelperLib;

public class Helper
{
    //Fråga om en string, om inget värde fråga igen. Trimma sen bort ev mellanslag i början och slut..
    public static string AskForNonEmptyString(string questionHere)
    {
        while(true)
        {
            Console.WriteLine(questionHere);
            string answer = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(answer))
            {
                Console.WriteLine("Please answer !");
            } 
            else
            {
                string trimmed = answer.Trim();
                return trimmed;
            }  
        }
    }

    public static string AskForEmail(string questionHere)
    {
        while(true)
        {
            Console.WriteLine(questionHere);
            string? answer = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(answer) || !answer.Contains('@'))
            {
                Console.WriteLine("Something went wrong");
                Console.WriteLine($"Your answer: {answer}");
                Console.WriteLine("Should be in format: name@name.com");
            } 
            else
            {
                string trimmed = answer.Trim();
                return trimmed;
            }  
        }
    }

    //Fråga om ett värde inom ett visst span.
    public static int AskForIntInRange(string questionHere,int minValue, int maxValue)
    {
        while(true)
        {
            Console.WriteLine(questionHere);
            string inputStr = Console.ReadLine();
            if(int.TryParse(inputStr, out int valueInt) && valueInt <= maxValue && valueInt >= minValue)
                return valueInt;
            else
            {
                Console.WriteLine($"Enter a number in range {minValue} - {maxValue}");
            }       
        } 
    }

    //Bara byta ut värdetypen mot decimal eller vad man behöver för stunden..
    public static int AskForInt(string questionHere)
    {
        while(true)
        {
            Console.WriteLine(questionHere);
            string inputStr = Console.ReadLine();
            if(int.TryParse(inputStr, out int valueInt))
                return valueInt;
            else
            {
                Console.WriteLine("Enter a number");
            }       
        } 
    }


    public static DateTime AskForDate(string question)
    {
        while (true)
        {
            Console.WriteLine(question);
            Console.WriteLine("Enter date: Year-Month-Day");
            string dateStr = Console.ReadLine();
            if(DateTime.TryParse(dateStr, out DateTime date))
                return date;
            else
                Console.WriteLine($"Try again - Entered text {dateStr}");
        }
    }

    public static int ReadSingleDigit()
    {
        Console.Write("Press 0-9");

        while (true)
        {
            ConsoleKeyInfo keyInfo = Console.ReadKey(true);

            if (char.IsDigit(keyInfo.KeyChar))
            {
                int value = int.Parse(keyInfo.KeyChar.ToString());
                Console.WriteLine(value);
                return value;
            }
        }
    }

    public static bool AskForYesOrNo(string questionHere)
    {
        Console.WriteLine($"{questionHere} - [Y]/[N]");
        while (true)
        {
            ConsoleKeyInfo keyInfo = Console.ReadKey(true);
            if (keyInfo.KeyChar == 'y' ||keyInfo.KeyChar == 'Y' )
            {
                return true;
            }
            else if (keyInfo.KeyChar == 'n' ||keyInfo.KeyChar == 'N')
            {
                return false;
            }
        }
    }

    public static int RandomNumber(int minvalue, int maxValue)
    {
        int randomNr = Random.Shared.Next(minvalue,maxValue+1);
        return randomNr;
    }

    public static void PauseToRead()
    {
        Console.WriteLine("Tryck på valfri Tangent för att forsätta");
        Console.ReadKey(true);
    }

    public static decimal AskForDecimal(string questionHere)
    {
        while(true)
        {
            Console.WriteLine(questionHere);
            string inputStr = Console.ReadLine();
            if(decimal.TryParse(inputStr, out decimal valueDecimal))
                return valueDecimal;
            else
            {
                Console.WriteLine("Enter a value");
            }       
        } 
    }

       
}
