// Foundation 4 - Exercise Tracking
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>();

        // Add sample workouts
        activities.Add(new Running("10 Dec 2026", 30, 4.8));
        activities.Add(new Cycling("11 Dec 2026", 45, 24));
        activities.Add(new Swimming("12 Dec 2026", 30, 30));

        // Display workout summaries
        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}
