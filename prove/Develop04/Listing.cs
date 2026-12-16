class Listing : BaseActivity
{
    private List<string> _prompts = new List<string>
    {
        "Who has helped you this week?",
        "What small things made you smile today?",
        "What skills are you glad you learned?"
    };

    public Listing()
        : base("Listing", "List as many good things as you can before time runs out.")
    {
    }

    public void RunActivity()
    {
        if (!StartActivity())
            return;

        Random random = new Random();
        Console.WriteLine(_prompts[random.Next(_prompts.Count)]);
        Console.WriteLine("Enter one item per line. Press Enter on a blank line to check the time.");
        RunCountDownMessage("Start in", 3, false);
        StartTimer();
        int count = 0;

        while (!HasTimerExpired())
        {
            Console.Write("> ");
            string item = Console.ReadLine();
            if (item == null)
                return;
            if (item != "" && !HasTimerExpired())
                count++;
        }

        Console.WriteLine($"You listed {count} items.");
        EndActivity();
    }
}
