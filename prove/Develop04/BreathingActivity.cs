class BreathingActivity : BaseActivity
{
    public BreathingActivity()
        : base("Breathing", "Relax and follow the countdown as you breathe in and out.")
    {
    }

    public void RunActivity()
    {
        if (StartActivity())
        {
            int remaining = GetDuration();

            // Split time between cycles
            int cycles = remaining / 10;
            if (remaining % 10 != 0)
                cycles++;

            while (cycles > 0)
            {
                int cycle = remaining / cycles;
                int inhale = cycle / 2;
                if (cycle == 10)
                    inhale = 4;

                if (cycle == 1)
                {
                    RunCountDownMessage("Breathe in...", 1, 500);
                    RunCountDownMessage("Breathe out...", 1, 500);
                }
                else
                {
                    RunCountDownMessage("Breathe in...", inhale, 1000);
                    RunCountDownMessage("Breathe out...", cycle - inhale, 1000);
                }

                remaining -= cycle;
                cycles--;
            }
            EndActivity();
        }
    }
}
