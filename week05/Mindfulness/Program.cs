/// Added option to view the amount of times each activity has been performed.
/// Author: Khanya Nyathikazi

using System;

class Program
{
    static void Main(string[] args)
    {
        bool isRunning = true;
        int breathingCount = 0;
        int reflectingCount = 0;
        int listingCount = 0;

        while (isRunning)
        {
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Show activity log");
            Console.WriteLine("  5. Quit");
            Console.WriteLine("Select a choice from the menu: ");
            int choice = int.Parse(Console.ReadLine());

            if (choice == 1)
            {
                Console.Clear();
                BreathingActivity activity = new BreathingActivity();
                activity.DisplayStartingMessage();
                activity.Run();
                breathingCount++;
            }
            else if (choice == 2)
            {
                Console.Clear();
                ReflectingActivity activity = new ReflectingActivity();
                activity.DisplayStartingMessage();
                activity.Run();
                reflectingCount++;
            }
            else if (choice == 3)
            {
                Console.Clear();
                ListingActivity activity = new ListingActivity();
                activity.DisplayStartingMessage();
                activity.Run();
                listingCount++;
            }
            else if (choice == 4)
            {
                Console.Clear();
                Console.WriteLine("Activity Log");
                Console.WriteLine("Number of times perfromed:");
                Console.WriteLine($"Breathing: {breathingCount}\nReflecting: {reflectingCount}\nListing: {listingCount}");
            }
            else if (choice == 5)
            {
                Console.WriteLine("\nGoodbye!");
                isRunning = false;
            }
        }
    }
}