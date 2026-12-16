// Level up every 100 points.
using System;

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        string choice = "0";

        while (choice != "6" && choice != "")
        {
            manager.ShowScore();
            Console.WriteLine("1. Create a goal");
            Console.WriteLine("2. List goals");
            Console.WriteLine("3. Save goals");
            Console.WriteLine("4. Load goals");
            Console.WriteLine("5. Record an event");
            Console.WriteLine("6. Quit (or press Enter)");
            Console.Write("Choose an option: ");
            choice = $"{Console.ReadLine()}";

            if (choice == "1")
                manager.CreateGoal();
            else if (choice == "2")
                manager.ListGoals();
            else if (choice == "3")
                manager.SaveGoals();
            else if (choice == "4")
                manager.LoadGoals();
            else if (choice == "5")
                manager.RecordEvent();
        }
    }
}

