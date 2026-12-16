class Reference
{
    private string _bookName;
    private int _chapter;
    private int _startVerse;
    private int _endVerse;

    public Reference(string bookName, int chapter, int verse)
    {
        _bookName = bookName;
        _chapter = chapter;
        _startVerse = verse;
        _endVerse = verse;
    }

    public Reference(string bookName, int chapter, int startVerse, int endVerse)
    {
        _bookName = bookName;
        _chapter = chapter;
        _startVerse = startVerse;
        _endVerse = endVerse;
    }

    public string GetReferenceString()
    {
        string reference = $"{_bookName} {_chapter}:{_startVerse}";
        if (_startVerse != _endVerse)
        {
            reference += $"-{_endVerse}";
        }
        return reference;
    }
}
