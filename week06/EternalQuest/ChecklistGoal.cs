public class ChecklistGoal : Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;

    public ChecklistGoal(string name, string description, int points, int target, int bonus) : base(name, description, points)
    {
        SetName(name);
        SetDescription(description);
        SetPoints(points);
        _target = target;
        _bonus = bonus;
        _amountCompleted = 0;
    }

    public override void RecordEvent()
    {
        _amountCompleted++;

        if (IsComplete())
        {
            int normalPoints = GetPoints();
            SetPoints(normalPoints + _bonus);
            Console.WriteLine($"Congratulations on reaching the target! You have earned {GetPoints()} points!");
        }
        else
        {
            Console.WriteLine($"Congratulations! You have earned {GetPoints()} points!");
        }
    }

    public override bool IsComplete()
    {
        return _amountCompleted == _target;
    }

    public override string GetStringRepresentation()
    {
        return $"ChecklistGoal:{GetName()},{GetDescription()},{GetPoints()},{_bonus},{_target},{_amountCompleted}";
    }

    public override string GetDetailsString()
    {
        string box;

        if (IsComplete())
        {
            box = "[X]";
        } 
        else
        {
            box = "[ ]";
        }
        
        return $"{box} {GetName()} ({GetDescription()}) ~~~~~~ Currently completed: {_amountCompleted}/{_target}";
    }

    public void SetCompletion(int amountCompleted)
    {
        _amountCompleted = amountCompleted;
    }
}