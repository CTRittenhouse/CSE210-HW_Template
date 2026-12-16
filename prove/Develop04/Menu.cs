class Menu
{
    public string GetChoice()
    {
        Console.WriteLine();
        Console.WriteLine("Mindfulness activities");
        Console.WriteLine("1. Breathing");
        Console.WriteLine("2. Reflection");
        Console.WriteLine("3. Listing");
        Console.WriteLine("4. Quit");
        Console.Write("Choose an activity: ");
        return Console.ReadLine();
    }
}
