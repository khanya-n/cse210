public class RunningActivity: Activity
{
    private float _distance;

    public RunningActivity(string date, int minutes, float distance): base(date, minutes)
    {
        SetDate(date);
        SetTimeInMinutes(minutes);
        SetActivityName("Running");
        _distance = distance;
    }

    protected override double CalculateDistance()
    {
        return _distance;
    }

    protected override double CalculatePace()
    {
        return GetMinutes() / _distance;
    }

    protected override double CalculateSpeed()
    {
        return _distance / GetMinutes() * 60;
    }
}