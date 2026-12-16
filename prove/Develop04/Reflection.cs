class Reflection : BaseActivity
{
    private List<string> _prompts = new List<string>
    {
        "Think of a time you solved a difficult problem.",
        "Remember a time you helped someone who was struggling.",
        "Think about a mistake that taught you something."
    };

    private List<string> _questions = new List<string>
    {
        "What was the hardest part?",
        "What helped you keep going?",
        "What would you do differently now?",
        "Who helped you along the way?",
        "How could you use what you learned?"
    };

    public Reflection()
        : base("Reflection", "Look back on a time you showed strength and consider what you learned.")
    {
    }

    public void RunActivity()
    {
        if (!StartActivity())
            return;

        Random random = new Random();
        Console.WriteLine(_prompts[random.Next(_prompts.Count)]);
        RunSpinnerMessage("Picture that experience", 4, false);
        StartTimer();
        while (!HasTimerExpired())
        {
            Console.WriteLine(_questions[random.Next(_questions.Count)]);
            RunSpinnerMessage("Think about it", 5, true);
        }
        EndActivity();
    }
}
