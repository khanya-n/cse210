public class Activity
{
    protected string _name;
    protected string _description;
    protected int _duration;

    public Activity()
    {
        
    }

    public void DisplayStartingMessage()
    {
        Console.WriteLine($"Welcome to the {_name} Activity.\n");
        Console.WriteLine(_description);
        Console.WriteLine("How long, in seconds, would you like your session to be? ");
        _duration = int.Parse(Console.ReadLine());
        Console.Clear();
        Console.Write("Get ready... ");
        ShowSpinner(4);
    }

    protected void DisplayEndingMessage()
    {
        Console.WriteLine("\nWell done!\n");
        ShowSpinner(2);
        Console.WriteLine($"You have completed {_duration} seconds of the {_name} Activity.\n");
        ShowSpinner(2);
        Console.Clear();
    }

    protected void ShowSpinner(int seconds)
    {
        List<char> spinnerChars = ['-', '\\', '|', '/'];
        int charMilliseconds = 250;

        for (int second = 0; second <= seconds; second++)
        {
            foreach (char character in spinnerChars)
            {
                Console.Write(character);
                Thread.Sleep(charMilliseconds);
                Console.Write("\b \b");
            }
        }
    }

    protected void ShowCountDown(int seconds)
    {
        int milliseconds = 1000;

        for (int second = seconds; second >= 1; second--)
        {
            Console.Write(second);
            Thread.Sleep(milliseconds);
            Console.Write("\b \b");
        }
    }
}