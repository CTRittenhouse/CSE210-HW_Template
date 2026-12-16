abstract class Activity
{
    private string _date;
    private int _minutes;
    private string _name;

    public Activity(string date, int minutes, string name)
    {
        _date = date;
        _minutes = minutes;
        _name = name;
    }

    public int GetMinutes()
    {
        return _minutes;
    }

    public abstract double GetDistance();

    public virtual double GetSpeed()
    {
        return GetDistance() * 60 / _minutes;
    }

    public virtual double GetPace()
    {
        return _minutes / GetDistance();
    }

    public string GetSummary()
    {
        return $"{_date} {_name} ({_minutes} min): Distance {GetDistance()} km, "
            + $"Speed {GetSpeed()} kph, Pace {GetPace()} min per km";
    }
}
