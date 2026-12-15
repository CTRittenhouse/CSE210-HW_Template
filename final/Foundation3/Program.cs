// Foundation 3 - Event Planning
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Event> events = new List<Event>();

        
        Address shop = new Address("125 Shop Lane", "Rexburg", "Idaho", "USA");
        Lecture lecture = new Lecture("Reading Wiring Diagrams",
            "Learn how to trace a circuit on a wiring diagram.",
            "January 12, 2027", "6:00 PM", shop, "Maria Lopez", 30);
        events.Add(lecture);

        Address hall = new Address("48 College Avenue", "Rexburg", "Idaho", "USA");
        Reception reception = new Reception("Engineering Alumni Night",
            "Meet local engineers and see student projects.",
            "January 15, 2027", "7:00 PM", hall, "alumni@example.com");
        events.Add(reception);

        Address park = new Address("82 Park Road", "Rigby", "Idaho", "USA");
        OutdoorGathering gathering = new OutdoorGathering("Classic Car Show",
            "Bring your car or come see the restorations.",
            "June 12, 2027", "10:00 AM", park, "Sunny with a high of 75 F");
        events.Add(gathering);

        // Display event messages
        foreach (Event item in events)
        {
            Console.WriteLine("Standard Details");
            Console.WriteLine(item.GetStandardDetails());
            Console.WriteLine();

            Console.WriteLine("Full Details");
            Console.WriteLine(item.GetFullDetails());
            Console.WriteLine();

            Console.WriteLine("Short Description");
            Console.WriteLine(item.GetShortDescription());
            Console.WriteLine();
        }
    }
}
