using System;

// This enum represents the days of the week.
// Enums are strongly-typed named constants.
public enum DaysOfWeek
{
    Sunday,
    Monday,
    Tuesday,
    Wednesday,
    Thursday,
    Friday,
    Saturday
}

class Program
{
    static void Main(string[] args)
    {
        // Ask the user to enter the current day of the week.
        Console.WriteLine("Please enter the current day of the week:");

        // Read the user's input as a string.
        string userInput = Console.ReadLine();

        try
        {
            // Try to convert the user's input into the DaysOfWeek enum.
            // Enum.Parse attempts to match the string to an enum value.
            DaysOfWeek currentDay = (DaysOfWeek)Enum.Parse(typeof(DaysOfWeek), userInput, true);

            // If successful, print the parsed enum value.
            Console.WriteLine("You entered: " + currentDay);
        }
        catch
        {
            // If parsing fails, show an error message.
            Console.WriteLine("Please enter an actual day of the week.");
        }

        // Keep the console window open.
        Console.WriteLine("\nPress Enter to exit.");
        Console.ReadLine();
    }
}
