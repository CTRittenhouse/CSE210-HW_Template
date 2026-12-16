class BaseActivity
{
    private string _name;
    private string _description;
    private int _duration;
    private DateTime _endTime;
    private int _count = 0;

    public BaseActivity(string name, string description)
    {
        _name = name;
        _description = description;
    }

    protected bool StartActivity()
    {
        Console.WriteLine();
        Console.WriteLine($"Welcome to {_name}.");
        Console.WriteLine(_description);
        _duration = 0;
        while (_duration <= 0)
        {
            Console.Write("How many seconds? ");
            string input = Console.ReadLine();
            if (input == null)
                return false;
            try
            {
                _duration = int.Parse(input);
            }
            catch (Exception)
            {
                _duration = 0;
            }
            if (_duration <= 0)
                Console.WriteLine("Enter a positive whole number.");
        }
        RunSpinnerMessage("Get ready", 3, false);
        return true;
    }

    protected void StartTimer()
    {
        _endTime = DateTime.Now.AddSeconds(_duration);
    }

    protected bool HasTimerExpired()
    {
        return DateTime.Now >= _endTime;
    }

    protected int GetSecondsLeft(int seconds)
    {
        DateTime now = DateTime.Now;

        while (seconds > 0 && now.AddSeconds(seconds - 1) >= _endTime)
            seconds--;
        return seconds;
    }

    protected int GetDuration()
    {
        return _duration;
    }

    protected void RunCountDownMessage(string message, int seconds, int delay)
    {
        Console.Write(message + " ");
        for (int i = seconds; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(delay);
            Console.Write("\b \b");
        }
        Console.WriteLine();
    }

    protected void RunSpinnerMessage(string message, int seconds, bool timed)
    {
        Console.Write(message + " ");
        string spinner = "|/-*";
        for (int i = 0; i < seconds * 4; i++)
        {
            if (timed && HasTimerExpired())
                break;
            Console.Write(spinner[i % spinner.Length]);
            Thread.Sleep(250);
            Console.Write("\b");
        }
        Console.WriteLine(" ");
    }

    protected void EndActivity()
    {
        _count++;
        RunSpinnerMessage("Well done!", 2, false);
        RunSpinnerMessage($"You completed {_duration} seconds of {_name}.", 2, false);
    }

    public void ShowCount()
    {
        Console.WriteLine($"{_name}: {_count}");
    }
}
