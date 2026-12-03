public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = [];
        _score = 0;
    }

    public void Start()
    {
        
    }

    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"Score: {_score}");
    }

    private void ListGoalNames()
    {
        int counter = 1;

        foreach (Goal goal in _goals)
        {
            Console.WriteLine($"{counter}. {goal.GetName()}");
            counter++;
        }
    }

    private void ListGoalDetails()
    {
        foreach (Goal goal in _goals)
        {
            Console.WriteLine($"{goal.GetDetailsString}\n");
        }
    }

    private void CreateGoal()
    {
        
    }

    private void RecordEvent()
    {
        
    }

    private void SaveGoals()
    {
        
    }

    private void LoadGoals()
    {
        
    }

}