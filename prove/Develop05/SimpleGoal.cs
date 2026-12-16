class SimpleGoal : BaseGoal
{
    private bool _complete;

    public SimpleGoal(string name, string description, int points, bool complete)
        : base(name, description, points, "Simple")
    {
        _complete = complete;
    }

    public override bool IsComplete()
    {
        return _complete;
    }

    public override int RecordEvent()
    {
        if (_complete)
            return 0;

        _complete = true;
        return GetPoints();
    }

    public override string GetFileString()
    {
        return $"{base.GetFileString()}|{_complete}";
    }
}
