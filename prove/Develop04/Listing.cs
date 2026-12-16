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
        if (StartActivity())
        {
            Random random = new Random();
            Console.WriteLine(_prompts[random.Next(_prompts.Count)]);
            Console.WriteLine("Enter one item per line. Press Enter to check the time.");
            RunCountDownMessage("Start in...", 5, 1000);

            List<string> items = new List<string>();
            StartTimer();
            int seconds = GetDuration();
            while (seconds > 0)
            {
                Console.Write($"{seconds} seconds left > ");
                string item = $"{Console.ReadLine()}";
                if (item == "")
                    Thread.Sleep(100);
                else if (!HasTimerExpired())
                    items.Add(item);

                seconds = GetSecondsLeft(seconds);
            }

            Console.WriteLine($"You listed {items.Count} items.");
            EndActivity();
        }
    }
}
