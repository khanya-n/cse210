public class SwimmingActivity: Activity
{
    private int _laps;

    public SwimmingActivity(string date, int minutes, int laps): base(date, minutes)
    {
        SetDate(date);
        SetTimeInMinutes(minutes);
        SetActivityName("Swimming");
        _laps = laps;
    }

    protected override double CalculateDistance()
    {
        return _laps * 50 / 1000.0;
    }

    protected override double CalculatePace()
    {
        return GetMinutes() / CalculateDistance();
    }

    protected override double CalculateSpeed()
    {
        return CalculateDistance() / GetMinutes() * 60 ;
    }
}