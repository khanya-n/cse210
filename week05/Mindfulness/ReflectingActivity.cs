public class ReflectingActivity: Activity
{
    private List<string> _prompts = [
        "Think of a time you were able to resolve a conflict.",
        "Think of a time when you completed a tough challenge.",
        "Think of a time when you decided to stop continuing a bad habit.",
        "Think of a time when you helped someone in need.",
        "Think of a time you chose to try doing something new."
    ];
    private List<string> _questions = [
        "How did you get started?", "What was your favourite thing about this experience?",
        "How did you feel when you completed this?", "What did you learn about yourself from this experince?",
        "What useful things did this experience teach you?", "Have you done something similar to this before?"
    ];
    private List<string> _selectedQuestions = [];
    private List<string> _selectedPrompts = [];

    public ReflectingActivity()
    {
        _name = "Reflection Activity";
        _description = "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.";
    }

    private string GetRandomPrompt()
    {
        Random randomSelector = new Random();
        int index = randomSelector.Next(0, _prompts.Count);
        string prompt = _prompts[index];
        _prompts.Remove(prompt);
        _selectedPrompts.Add(prompt);

        return prompt;
    }

    private string GetRandomQuestion()
    {
        Random randomSelector = new Random();
        int index = randomSelector.Next(0, _questions.Count);
        string question = _questions[index];
        _questions.Remove(question);
        _selectedQuestions.Add(question);

        return question;
    }

    private void DisplayPrompt()
    {
        Console.WriteLine($"\nConsider the following prompt:\n\n{GetRandomPrompt()}");
    }

    private void DisplayQuestions()
    {
        for (int count = 1; count <= _questions.Count; count++)
        {
            Console.WriteLine($"> {GetRandomQuestion()} ");
            ShowSpinner(10);
        }
    }

    public void Run()
    {
        DateTime startingTime = DateTime.Now;
        DateTime endingTime = startingTime.AddSeconds(_duration);

        while(endingTime >= DateTime.Now)
        {
            DisplayPrompt();
            Console.WriteLine("\nWhen you have something in mind, press enter to continue.");
            Console.ReadLine();
            Console.WriteLine("\nNow ponder on each of the following questions about this experience.");
            Console.Write("\nYou may begin in: ");
            ShowCountDown(5);
            Console.Clear();

            DisplayQuestions();
        }

        DisplayEndingMessage();
    }
}