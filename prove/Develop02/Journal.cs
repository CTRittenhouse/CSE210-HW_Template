using System.IO;

class Journal
{
    List<JournalEntry> _journalEntries = new List<JournalEntry>();

    public void AddJournalEntry(JournalEntry journalEntry)
    {
        _journalEntries.Add(journalEntry);
    }
    public void DisplayJournal()
    {
        if (_journalEntries.Count == 0)
        {
            Console.WriteLine("Your journal is empty.");
            return;
        }

        foreach (JournalEntry entry in _journalEntries)
        {
            entry.DisplayJournalEntry();
        }
    }

    public void SaveToFile(string fileName)
    {
        using (StreamWriter outputFile = new StreamWriter(fileName))
        {
            foreach (JournalEntry entry in _journalEntries)
            {
                outputFile.WriteLine(entry.CreateFileSystemString());
            }
        }
    }

    public void LoadFromFile(string fileName)
    {
        // Replace the journal only after every entry loads successfully.
        List<JournalEntry> loadedEntries = new List<JournalEntry>();
        foreach (string line in File.ReadAllLines(fileName))
        {
            JournalEntry entry = new JournalEntry();
            entry.LoadFromFileSystemString(line);
            loadedEntries.Add(entry);
        }

        _journalEntries = loadedEntries;
    }
}
