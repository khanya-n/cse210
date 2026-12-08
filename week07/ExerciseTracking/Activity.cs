public abstract class Activity
{
    private string _date;
    private int _time;
    private string _name;

    public Activity(string date, int minutes)
    {
        _date = date;
        _time = minutes;
        _name = "Activity";
    }

    protected abstract double CalculateDistance();

    protected abstract double CalculateSpeed();

    protected abstract double CalculatePace();

    public string GetSummary()
    {
        return $"{_date} {_name} ({_time} min) - Distance: {CalculateDistance()} km, Speed: {CalculateSpeed()} km/h, Pace: {CalculatePace().ToString("0.00")} min/km";
    }

    protected void SetDate(string date)
    {
        _date = date;
    }

    protected void SetTimeInMinutes(int minutes)
    {
        _time = minutes;
    }

    protected double GetMinutes()
    {
        return _time;
    }

    protected void SetActivityName(string activityName)
    {
        _name = activityName;
    }
}