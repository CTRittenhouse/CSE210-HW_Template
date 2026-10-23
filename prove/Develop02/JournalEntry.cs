using System;

class JournalEntry
{
    string _date;

    string _prompt;

    string _response;

    private List<string> _prompts = new List<string>
    {
        "How are you feeling today? ",
        "Who did you talk to today? ",
        "What did you learn today? ",
        "What was the best part of your day? ",
        "What are you grateful for today? "
    };
    public void CreateJournalEntry()
    {
        Random randomGenerator = new Random();
        int randomIndex = randomGenerator.Next(_prompts.Count);
        _prompt = _prompts[randomIndex];
        
        _date = DateTime.Now.ToShortDateString();
        Console.WriteLine(_prompt);
        _response = Console.ReadLine(); 
    }

    public void DisplayJournalEntry()
    {
        Console.WriteLine($"Date: {_date} - Prompt: {_prompt}");
        Console.WriteLine(_response);
        Console.WriteLine();
    }

    public string CreateFileSystemString()
    {
        return $"{_date}#{_prompt}#{_response}";
    }

    public void LoadFromFileSystemString(string line)
    {
        // Limit the split so a # in the response remains part of the response.
        string[] parts = line.Split(new char[] { '#' }, 3);
        if (parts.Length != 3)
        {
            throw new FormatException("An entry must contain a date, prompt, and response.");
        }

        _date = parts[0];
        _prompt = parts[1];
        _response = parts[2];
    }

}
