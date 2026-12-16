class BreathingActivity : BaseActivity
{
    public BreathingActivity()
        : base("Breathing", "Relax and follow the countdown as you breathe in and out.")
    {
    }

    public void RunActivity()
    {
        if (!StartActivity())
            return;

        StartTimer();
        while (!HasTimerExpired())
        {
            RunCountDownMessage("Breathe in", 4, true);
            RunCountDownMessage("Breathe out", 6, true);
        }
        EndActivity();
    }
}
