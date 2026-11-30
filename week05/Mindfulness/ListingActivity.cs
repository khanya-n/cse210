public class ListingActivity: Activity
{
    private List<string> _prompts = [
        "Who are the most important people in your life?", "Who have you helped this week?",
        "What are your biggest strengths?", "What are you most proud of doing this week?",
        "When did you feel a sense of accomplishment this month?"
    ];
    private int _count;

    public ListingActivity()
    {
        _name = "Listing";
        _description = "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.";
        _count = _prompts.Count;
    }

    private string GetRandomPrompt()
    {
        Random randomSelector = new Random();
        int index = randomSelector.Next(0, _count);
        string prompt = _prompts[index];

        return prompt;
    }

    private List<string> GetListFromUser(bool isRunning, DateTime end)
    {
        List<string> responses = [];
        Console.Write("\n");

        while (isRunning)
        {
            Console.Write("> ");
            responses.Add(Console.ReadLine());
            isRunning = end >= DateTime.Now;
        }

        return responses;
    }

    public void Run()
    {
        List<string> responses;
        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(_duration);
        bool isRunning = endTime >= DateTime.Now;

        Console.WriteLine("\nList as many responses you can to the following prompt:");
        Console.WriteLine(GetRandomPrompt());
        Console.WriteLine("You may begin in: ");
        ShowCountDown(5);

        responses = GetListFromUser(isRunning, endTime);

        _count = responses.Count;

        Console.WriteLine($"You listed {_count} items!");
        DisplayEndingMessage();
    }
}