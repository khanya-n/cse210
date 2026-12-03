public abstract class Goal
{
    private string _shortName;
    private string _description;
    private int _points;

    public Goal(string name, string description, int points)
    {
        _shortName = name;
        _description = description;
        _points = points;
    }

    public abstract void RecordEvent();

    public abstract bool IsComplete();

    public abstract string GetStringRepresentation();

    public virtual string GetDetailsString()
    {
        return "";
    }

    public string GetName()
    {
        return _shortName;
    }

    protected void SetName(string name)
    {
        _shortName = name;
    }

    protected void SetDescription(string description)
    {
        _description = description;
    } 

    protected void SetPoints(int points)
    {
        _points = points;
    }
}