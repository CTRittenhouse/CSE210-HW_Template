using System;

class Program
{
    static void Main(string[] args)
    {
        Journal myJournal = new Journal();
        Menu menu = new Menu();
        string choice = "";

        while (choice != "5")
        {
            menu.MenuChoices();
            Console.Write("Choose an option: ");
            choice = Console.ReadLine();

            // End cleanly if terminal input is closed.
            if (choice == null)
            {
                break;
            }

            try
            {
                switch (choice)
                {
                    case "1":
                        JournalEntry myJournalEntry = new JournalEntry();
                        myJournalEntry.CreateJournalEntry();
                        myJournal.AddJournalEntry(myJournalEntry);
                        break;
                    case "2":
                        myJournal.DisplayJournal();
                        break;
                    case "3":
                        Console.Write("Filename to save: ");
                        myJournal.SaveToFile(Console.ReadLine());
                        Console.WriteLine("Journal saved.");
                        break;
                    case "4":
                        Console.Write("Filename to load: ");
                        myJournal.LoadFromFile(Console.ReadLine());
                        Console.WriteLine("Journal loaded.");
                        break;
                    case "5":
                        Console.WriteLine("Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Please choose a number from 1 to 5.");
                        break;
                }
            }
            catch (System.IO.IOException error)
            {
                Console.WriteLine($"File error: {error.Message}");
            }
            catch (UnauthorizedAccessException error)
            {
                Console.WriteLine($"Cannot access that file: {error.Message}");
            }
            catch (ArgumentException error)
            {
                Console.WriteLine($"Invalid filename: {error.Message}");
            }
            catch (FormatException error)
            {
                Console.WriteLine($"Cannot load the journal: {error.Message}");
            }

            Console.WriteLine();
        }
    }
}
