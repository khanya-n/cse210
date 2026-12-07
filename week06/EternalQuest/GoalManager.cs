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
        bool isRunning = true;

        while (isRunning)
        {
            DisplayPlayerInfo();
            Console.WriteLine("\nMenu Options:");
            Console.WriteLine("    1. Create New Goal");
            Console.WriteLine("    2. List Goals");
            Console.WriteLine("    3. Save Goals");
            Console.WriteLine("    4. Load Goals");
            Console.WriteLine("    5. Record Event");
            Console.WriteLine("    6. Quit");
            Console.WriteLine("Select a choice from the menu: ");
            int choice = int.Parse(Console.ReadLine());

            if (choice == 1)
            {
                CreateGoal();
            }
            else if (choice == 2)
            {
                ListGoalDetails();
            }
            else if (choice == 3)
            {
                SaveGoals();
            }
            else if (choice == 4)
            {
                LoadGoals();
            }
            else if (choice == 5)
            {
                RecordEvent();
            }
            else if (choice == 6)
            {
                Console.WriteLine("\nGood bye!");
                isRunning = false;
            }
        }
    }

    private void DisplayPlayerInfo()
    {
        Console.WriteLine($"You have {_score} points.");
    }

    private void ListGoalNames()
    {
        int counter = 1;
        Console.WriteLine("Goals:");

        foreach (Goal goal in _goals)
        {
            Console.WriteLine($"{counter}. {goal.GetName()}");
            counter++;
        }
    }

    private void ListGoalDetails()
    {
        int counter = 1;
        Console.WriteLine("Goals:");

        foreach (Goal goal in _goals)
        {
            Console.WriteLine($"{counter}. {goal.GetDetailsString()}");
            counter++;
        }

        Console.WriteLine();
    }

    private void CreateGoal()
    {
        Console.WriteLine("The types of goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.WriteLine("Which type of goal would you like to create? ");
        int goalChoice = int.Parse(Console.ReadLine());
        Console.WriteLine("What is the name of your goal? ");
        string goalName = Console.ReadLine();
        Console.WriteLine("Give a short description of it: ");
        string description = Console.ReadLine();
        Console.WriteLine("How many points do you want associated with this goal? ");
        int points = int.Parse(Console.ReadLine());

        if (goalChoice == 1)
        {
            SimpleGoal simpleGoal = new SimpleGoal(goalName, description, points);
            _goals.Add(simpleGoal);  
        }
        if (goalChoice == 2)
        {
            EternalGoal eternalGoal = new EternalGoal(goalName, description, points);
            _goals.Add(eternalGoal);
        }
        if (goalChoice == 3)
        {
            Console.WriteLine("How many times does this goal need to be completed to receive a bonus? ");
            int bonusTarget = int.Parse(Console.ReadLine());
            Console.WriteLine("How many bonus points does this earn? ");
            int bonusPoints = int.Parse(Console.ReadLine());
            ChecklistGoal checklistGoal = new ChecklistGoal(goalName, description, points, bonusTarget, bonusPoints);
            _goals.Add(checklistGoal);
        }
    }

    private void RecordEvent()
    {
        ListGoalNames();
        Console.WriteLine("Which goal did you accomplish? ");
        int goalIndex = int.Parse(Console.ReadLine()) - 1;
        Goal completedGoal = _goals[goalIndex];
        completedGoal.RecordEvent();
        
        _score += completedGoal.GetPoints();

        Console.WriteLine($"You now have {_score} points.");
    }

    private void SaveGoals()
    {
        Console.WriteLine("What is the name of the file that will store the goals? ");
        string fileName = Console.ReadLine();

        using (StreamWriter goalsFile = new StreamWriter(fileName))
        {
            goalsFile.WriteLine(_score);

            foreach (Goal goal in _goals)
            {
                goalsFile.WriteLine(goal.GetStringRepresentation());
            }
        }
    }

    private void LoadGoals()
    {
        Console.WriteLine("What is the name of your goals file? ");
        string fileName = Console.ReadLine();
        string[] lines = System.IO.File.ReadAllLines(fileName);
        _score = int.Parse(lines[0]);

        foreach (string line in lines)
        {
            string[] parts = line.Split(":");

            if (parts[0] == "SimpleGoal")
            {
                string[] goalInfo = parts[1].Split(",");
                SimpleGoal newGoal = new SimpleGoal(goalInfo[0], goalInfo[1], int.Parse(goalInfo[2]));
                newGoal.SetCompletion(goalInfo[3]);
                _goals.Add(newGoal);
            }
            else if (parts[0] == "EternalGoal")
            {
                string[] goalInfo = parts[1].Split(",");
                EternalGoal newGoal = new EternalGoal(goalInfo[0], goalInfo[1], int.Parse(goalInfo[2]));
                _goals.Add(newGoal);
            }
            else if (parts[0] == "ChecklistGoal")
            {
                string[] goalInfo = parts[1].Split(",");
                ChecklistGoal newGoal = new ChecklistGoal(goalInfo[0], goalInfo[1], int.Parse(goalInfo[2]), int.Parse(goalInfo[4]), int.Parse(goalInfo[3]));
                newGoal.SetCompletion(int.Parse(goalInfo[5]));
                _goals.Add(newGoal);
            }
        }
    }

}