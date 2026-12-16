// Scripture Memorizer
// Random passages, no repeated words
using System;

class Program
{
    static void Main(string[] args)
    {
        List<Scripture> scriptures = new List<Scripture>();
        scriptures.Add(new Scripture("Moses", 1, 39,
            "For behold, this is my work and my glory—to bring to pass the immortality and eternal life of man."));
        scriptures.Add(new Scripture("Proverbs", 3, 5, 6,
            "Trust in the Lord with all thine heart; and lean not unto thine own understanding. " +
            "In all thy ways acknowledge him, and he shall direct thy paths."));

        Random random = new Random();
        Scripture myScripture = scriptures[random.Next(scriptures.Count)];

        Console.Clear();
        myScripture.ShowScripture();

        while (!myScripture.IsCompletelyHidden())
        {
            Console.WriteLine();
            Console.Write("Press Enter to continue or type quit: ");
            string answer = Console.ReadLine();
            if (answer == "quit" || answer == null)
            {
                break;
            }

            if (answer == "")
            {
                myScripture.HideRandomWords(3);
                Console.Clear();
                myScripture.ShowScripture();
            }
        }
    }
}
