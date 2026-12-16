abstract class BaseGoal
{
    private string _name;
    private string _description;
    private int _points;
    private string _goalType;

    public BaseGoal(string name, string description, int points, string goalType)
    {
        _name = name;
        _description = description;
        _points = points;
        _goalType = goalType;
    }

    protected int GetPoints()
    {
        return _points;
    }

    public virtual string GetConsoleString()
    {
        string mark = " ";
        if (IsComplete())
            mark = "X";

        return $"[{mark}] {_goalType}: {_name} ({_description}) - {_points} points";
    }

    public virtual string GetFileString()
    {
        return $"{_goalType}|{_name}|{_description}|{_points}";
    }

    public abstract bool IsComplete();
    public abstract int RecordEvent();
}
