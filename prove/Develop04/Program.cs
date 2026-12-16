// I added session counts.
using System;

class Program
{
    static void Main(string[] args)
    {
        BreathingActivity breathing = new BreathingActivity();
        Reflection reflection = new Reflection();
        Listing listing = new Listing();
        Menu menu = new Menu();

        string choice = menu.GetChoice();
        while (choice != "4" && choice != null)
        {
            if (choice == "1")
                breathing.RunActivity();
            else if (choice == "2")
                reflection.RunActivity();
            else if (choice == "3")
                listing.RunActivity();
            else
                Console.WriteLine("Choose 1 through 4.");

            choice = menu.GetChoice();
        }

        Console.WriteLine("Activities completed this session:");
        breathing.ShowCount();
        reflection.ShowCount();
        listing.ShowCount();
    }
}
