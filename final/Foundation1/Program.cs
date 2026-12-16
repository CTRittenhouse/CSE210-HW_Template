// Foundation 1 - Videos and Comments
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        // Add shop videos
        Video tires = new Video("Reading Tire Wear", "Harry Belafonte", 245);
        tires.AddComment(new Comment("Sam", "Mine are worn on both edges."));
        tires.AddComment(new Comment("Amy", "The close up shots helped."));
        tires.AddComment(new Comment("Ben", "Can you cover uneven wear next?"));
        videos.Add(tires);

        Video wiring = new Video("Making a Wiring Harness", "Jonny Lingo", 518);
        wiring.AddComment(new Comment("Mike", "Where did you get those labels?"));
        wiring.AddComment(new Comment("Jen", "I use the same crimpers."));
        wiring.AddComment(new Comment("Cole", "That board keeps everything straight."));
        wiring.AddComment(new Comment("Dan", "How long did the whole job take?"));
        videos.Add(wiring);

        Video tools = new Video("Organizing My Toolbox", "Billy Jean", 192);
        tools.AddComment(new Comment("Alex", "I need those socket rails."));
        tools.AddComment(new Comment("Kim", "My top drawer looks like your before picture."));
        tools.AddComment(new Comment("Joe", "You still have your 10 mm socket?"));
        videos.Add(tools);

        // Display each video
        foreach (Video video in videos)
        {
            video.Display();
        }
    }
}
