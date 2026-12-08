public class CyclingActivity: Activity
{
    private double _speed;

    public CyclingActivity(string date, int minutes, double speed): base(date, minutes)
    {
        SetDate(date);
        SetTimeInMinutes(minutes);
        SetActivityName("Cycling");
        _speed = speed;
    }

    protected override double CalculateDistance()
    {
        return _speed / 60 * GetMinutes();
    }

    protected override double CalculatePace()
    {
        return 60 / _speed;
    }

    protected override double CalculateSpeed()
    {
        return _speed;
    }
}