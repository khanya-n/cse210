using System;

class Program
{
    static void Main(string[] args)
    {
        RunningActivity running = new RunningActivity("21 Nov 2026", 30, 4.25);
        CyclingActivity cycling = new CyclingActivity("28 Nov 2026", 42, 13);
        SwimmingActivity swimming = new SwimmingActivity("27 Nov 2026", 24, 18);
        List<Activity> activities = [running, cycling, swimming];

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}