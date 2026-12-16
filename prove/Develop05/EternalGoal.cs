class EternalGoal : BaseGoal
{
    public EternalGoal(string name, string description, int points)
        : base(name, description, points, "Eternal")
    {
    }

    public override bool IsComplete()
    {
        return false;
    }

    public override int RecordEvent()
    {
        return GetPoints();
    }
}
