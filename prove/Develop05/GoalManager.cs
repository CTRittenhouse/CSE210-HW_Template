using System.IO;

class GoalManager
{
    private List<BaseGoal> _goals = new List<BaseGoal>();
    private int _score = 0;

    public void ShowScore()
    {
        int level = _score / 100 + 1;
        Console.WriteLine();
        Console.WriteLine($"Score: {_score} points   Level: {level}");
        Console.WriteLine($"{100 - _score % 100} points until the next level.");
    }

    private string ReadText(string prompt)
    {
        Console.Write(prompt);
        string text = $"{Console.ReadLine()}";
        while (text.Split('|').Length > 1)
        {
            Console.Write("Enter text without a | character: ");
            text = $"{Console.ReadLine()}";
        }
        return text;
    }

    private int ReadNumber(string prompt)
    {
        string input = ReadText(prompt);
        while (input != "")
        {
            try
            {
                int number = int.Parse(input);
                if (number > 0)
                    return number;
            }
            catch (Exception)
            {
                Console.WriteLine("Please use digits only.");
            }
            input = ReadText("Enter a positive whole number: ");
        }
        return 0;
    }

    public void CreateGoal()
    {
        Console.Write("1. Simple   2. Eternal   3. Checklist: ");
        string choice = Console.ReadLine();
        if (choice == "1" || choice == "2" || choice == "3")
        {
            string name = ReadText("Goal name: ");
            string description = ReadText("Description: ");
            int points = ReadNumber("Points per event: ");

            if (name == "" || description == "" || points == 0)
                Console.WriteLine("Goal canceled.");
            else if (choice == "1")
                _goals.Add(new SimpleGoal(name, description, points, false));
            else if (choice == "2")
                _goals.Add(new EternalGoal(name, description, points));
            else
            {
                int target = ReadNumber("How many times? ");
                int bonus = ReadNumber("Completion bonus: ");
                if (target > 0 && bonus > 0)
                    _goals.Add(new ChecklistGoal(name, description, points, target, bonus, 0));
                else
                    Console.WriteLine("Goal canceled.");
            }
        }
    }

    public void ListGoals()
    {
        if (_goals.Count == 0)
            Console.WriteLine("No goals yet.");

        int number = 1;
        foreach (BaseGoal goal in _goals)
        {
            Console.WriteLine($"{number}. {goal.GetConsoleString()}");
            number++;
        }
    }

    public void RecordEvent()
    {
        ListGoals();
        if (_goals.Count > 0)
        {
            int number = ReadNumber("Goal number: ");
            if (number < 1 || number > _goals.Count)
                Console.WriteLine("That goal is not listed.");
            else if (_goals[number - 1].IsComplete())
                Console.WriteLine("That goal is already complete.");
            else
            {
                BaseGoal goal = _goals[number - 1];
                int points = goal.RecordEvent();
                _score += points;
                Console.WriteLine($"You earned {points} points!");
            }
        }
    }

    public void SaveGoals()
    {
        Console.Write("File to save: ");
        string fileName = Console.ReadLine();
        try
        {
            using (StreamWriter file = new StreamWriter(fileName))
            {
                file.WriteLine(_score);
                foreach (BaseGoal goal in _goals)
                    file.WriteLine(goal.GetFileString());
            }
            Console.WriteLine("Goals saved.");
        }
        catch (Exception)
        {
            Console.WriteLine("Could not save the file.");
        }
    }

    private bool ReadGoal(string line, List<BaseGoal> goals)
    {
        string[] parts = line.Split('|');
        if (parts.Length < 4 || parts[1] == "" || parts[2] == "")
            return false;

        int points = int.Parse(parts[3]);
        if (points <= 0)
            return false;

        if (parts[0] == "Simple" && parts.Length == 5)
        {
            if (parts[4] != "True" && parts[4] != "False")
                return false;

            goals.Add(new SimpleGoal(parts[1], parts[2], points, parts[4] == "True"));
        }
        else if (parts[0] == "Eternal" && parts.Length == 4)
            goals.Add(new EternalGoal(parts[1], parts[2], points));
        else if (parts[0] == "Checklist" && parts.Length == 7)
        {
            int target = int.Parse(parts[4]);
            int bonus = int.Parse(parts[5]);
            int count = int.Parse(parts[6]);
            if (target <= 0 || bonus <= 0 || count < 0 || count > target)
                return false;

            goals.Add(new ChecklistGoal(parts[1], parts[2], points, target, bonus, count));
        }
        else
            return false;

        return true;
    }

    public void LoadGoals()
    {
        Console.Write("File to load: ");
        string fileName = Console.ReadLine();
        try
        {
            string[] lines = File.ReadAllLines(fileName);
            int score = int.Parse(lines[0]);
            List<BaseGoal> goals = new List<BaseGoal>();
            bool valid = score >= 0;
            for (int i = 1; i < lines.Length && valid; i++)
            {
                valid = ReadGoal(lines[i], goals);
            }

            // Replace after checking file
            if (valid)
            {
                _goals = goals;
                _score = score;
                Console.WriteLine("Goals loaded.");
            }
            else
                Console.WriteLine("Invalid file. Nothing loaded.");
        }
        catch (Exception)
        {
            Console.WriteLine("Could not load the file.");
        }
    }
}
