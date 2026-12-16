class ChecklistGoal : BaseGoal
{
    private int _target;
    private int _bonus;
    private int _count;

    public ChecklistGoal(string name, string description, int points, int target, int bonus, int count)
        : base(name, description, points, "Checklist")
    {
        _target = target;
        _bonus = bonus;
        _count = count;
    }

    public override bool IsComplete()
    {
        return _count >= _target;
    }

    public override int RecordEvent()
    {
        if (IsComplete())
            return 0;

        _count++;
        if (IsComplete())
            return GetPoints() + _bonus;

        return GetPoints();
    }

    public override string GetConsoleString()
    {
        return $"{base.GetConsoleString()} - Completed {_count}/{_target} times, bonus: {_bonus}";
    }

    public override string GetFileString()
    {
        return $"{base.GetFileString()}|{_target}|{_bonus}|{_count}";
    }
}
