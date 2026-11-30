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
        _name = "Listing Activity";
        _description = "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.";
        _count = _prompts.Count;
    }

    private string GetRandomPrompt()
    {
        Random randomSelector = new Random();
        int index = randomSelector.Next(0, _count);

        return _prompts[index];
    }
}