using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the YouTubeVideos Project.");
        Video video1 = new Video("Building a Birdhouse", "Crafting with Noah", 735);
        video1.AddComment(new Comment("Emma", "The cut list was easy to follow."));
        video1.AddComment(new Comment("Leo", "My kids loved helping with this project."));
        video1.AddComment(new Comment("Priya", "Which wood did you use for the roof?"));

        Video video2 = new Video("Sunrise Yoga Flow", "Mindful Maya", 1284);
        video2.AddComment(new Comment("Nora", "This was a perfect start to my morning."));
        video2.AddComment(new Comment("Eli", "Your pacing makes this very relaxing."));
        video2.AddComment(new Comment("Zoe", "Can you make a longer evening session?"));

        Video video3 = new Video("Exploring the Night Sky", "Science with Omar", 956);
        video3.AddComment(new Comment("Ben", "I spotted Saturn after watching this."));
        video3.AddComment(new Comment("Iris", "The constellation explanations were clear."));
        video3.AddComment(new Comment("Kai", "Please cover deep-sky objects next."));

        List<Video> videos = new List<Video>();
        videos.Add(video1);
        videos.Add(video2);
        videos.Add(video3);

        foreach (Video video in videos)
        {
            Console.WriteLine($"Title: {video.Title}");
            Console.WriteLine($"Author: {video.Author}");
            Console.WriteLine($"Length: {video.Length} seconds");
            Console.WriteLine($"Comments: {video.GetCommentCount()}");

            foreach (Comment comment in video.Comments)
            {
                Console.WriteLine($"  {comment.Name}: {comment.Text}");
            }

            Console.WriteLine();
        }
    }
}