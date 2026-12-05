using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

// Creativity: This program uses different prompts before repeating them,
// and it saves a simple log of completed activities.

class Program
{
    static void Main(string[] args)
    {
        bool keepGoing = true;

        while (keepGoing)
        {
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflection activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Quit");
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine();
            Activity activity = null;

            if (choice == "1")
            {
                activity = new BreathingActivity();
            }
            else if (choice == "2")
            {
                activity = new ReflectionActivity();
            }
            else if (choice == "3")
            {
                activity = new ListingActivity();
            }
            else if (choice == "4")
            {
                keepGoing = false;
            }
            else
            {
                Console.WriteLine("Please enter a number from 1 to 4.");
                Thread.Sleep(1000);
            }

            if (activity != null)
            {
                activity.Run();
                SaveLog(activity.GetName());
            }
        }
    }

    static void SaveLog(string activityName)
    {
        string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") +
                      " - " + activityName + " completed";
        File.AppendAllText("mindfulness_log.txt", line + Environment.NewLine);
    }
}

class Activity
{
    private string _name;
    private string _description;
    private int _duration;

    public Activity(string name, string description)
    {
        _name = name;
        _description = description;
    }

    public string GetName()
    {
        return _name;
    }

    public void Run()
    {
        DisplayStartingMessage();

        Console.Write("How long, in seconds, would you like for your session? ");
        _duration = GetPositiveNumber();

        Console.WriteLine();
        Console.WriteLine("Get ready...");
        ShowSpinner(3);

        RunActivity();
        DisplayEndingMessage();
    }

    public int GetDuration()
    {
        return _duration;
    }

    public virtual void RunActivity()
    {
    }

    private void DisplayStartingMessage()
    {
        Console.WriteLine("Welcome to the " + _name + ".");
        Console.WriteLine();
        Console.WriteLine(_description);
        Console.WriteLine();
    }

    private void DisplayEndingMessage()
    {
        Console.WriteLine();
        Console.WriteLine("Well done!!");
        ShowSpinner(3);
        Console.WriteLine();
        Console.WriteLine("You have completed another " + _duration +
                          " seconds of the " + _name + ".");
        ShowSpinner(3);
    }

    private int GetPositiveNumber()
    {
        int number;
        string answer = Console.ReadLine();

        while (!int.TryParse(answer, out number) || number <= 0)
        {
            Console.Write("Please enter a positive whole number: ");
            answer = Console.ReadLine();
        }

        return number;
    }

    public void ShowSpinner(int seconds)
    {
        char[] symbols = { '|', '/', '-', '\\' };
        DateTime endTime = DateTime.Now.AddSeconds(seconds);
        int i = 0;

        while (DateTime.Now < endTime)
        {
            Console.Write(symbols[i]);
            Thread.Sleep(250);
            Console.Write("\b \b");
            i++;

            if (i >= symbols.Length)
            {
                i = 0;
            }
        }
    }

    public void ShowCountdown(int seconds)
    {
        for (int i = seconds; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            Console.Write("\b");

            if (i >= 10)
            {
                Console.Write("\b");
            }

            Console.Write("  ");

            if (i >= 10)
            {
                Console.Write("\b\b");
            }
            else
            {
                Console.Write("\b");
            }
        }
    }

    public Queue<string> MakeShuffledQueue(List<string> items)
    {
        List<string> copy = new List<string>(items);
        Random random = new Random();

        for (int i = copy.Count - 1; i > 0; i--)
        {
            int randomIndex = random.Next(i + 1);
            string temporary = copy[i];
            copy[i] = copy[randomIndex];
            copy[randomIndex] = temporary;
        }

        Queue<string> queue = new Queue<string>();
        foreach (string item in copy)
        {
            queue.Enqueue(item);
        }

        return queue;
    }
}

class BreathingActivity : Activity
{
    public BreathingActivity()
        : base("Breathing Activity",
        "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {
    }

    public override void RunActivity()
    {
        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());
        bool breathingIn = true;

        while (DateTime.Now < endTime)
        {
            if (breathingIn)
            {
                Console.WriteLine("Breathe in...");
            }
            else
            {
                Console.WriteLine("Breathe out...");
            }

            int secondsLeft = (int)Math.Ceiling((endTime - DateTime.Now).TotalSeconds);
            int pauseSeconds = breathingIn ? 4 : 6;

            if (pauseSeconds > secondsLeft)
            {
                pauseSeconds = secondsLeft;
            }

            if (pauseSeconds > 0)
            {
                ShowCountdown(pauseSeconds);
                Console.WriteLine();
            }

            breathingIn = !breathingIn;
        }
    }
}

class ReflectionActivity : Activity
{
    private List<string> _prompts = new List<string>
    {
        "Think of a time when you stood up for someone else.",
        "Think of a time when you did something really difficult.",
        "Think of a time when you helped someone in need.",
        "Think of a time when you did something truly selfless."
    };

    private List<string> _questions = new List<string>
    {
        "Why was this experience meaningful to you?",
        "Have you ever done anything like this before?",
        "How did you get started?",
        "How did you feel when it was complete?",
        "What made this time different than other times when you were not as successful?",
        "What is your favorite thing about this experience?",
        "What could you learn from this experience that applies to other situations?",
        "What did you learn about yourself through this experience?",
        "How can you keep this experience in mind in the future?"
    };

    public ReflectionActivity()
        : base("Reflection Activity",
        "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life.")
    {
    }

    public override void RunActivity()
    {
        Queue<string> promptQueue = MakeShuffledQueue(_prompts);
        Queue<string> questionQueue = MakeShuffledQueue(_questions);

        Console.WriteLine("Consider the following prompt:");
        Console.WriteLine();
        Console.WriteLine("--- " + promptQueue.Dequeue() + " ---");
        Console.WriteLine();
        Console.WriteLine("When you have something in mind, press Enter to continue.");
        Console.ReadLine();

        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());

        while (DateTime.Now < endTime)
        {
            if (questionQueue.Count == 0)
            {
                questionQueue = MakeShuffledQueue(_questions);
            }

            Console.WriteLine();
            Console.WriteLine("> " + questionQueue.Dequeue());

            int secondsLeft = (int)Math.Ceiling((endTime - DateTime.Now).TotalSeconds);
            if (secondsLeft > 0)
            {
                ShowSpinner(secondsLeft < 5 ? secondsLeft : 5);
            }
        }
    }
}

class ListingActivity : Activity
{
    private List<string> _prompts = new List<string>
    {
        "Who are people that you appreciate?",
        "What are personal strengths of yours?",
        "Who are people that you have helped this week?",
        "When have you felt the Holy Ghost this month?",
        "Who are some of your personal heroes?"
    };

    public ListingActivity()
        : base("Listing Activity",
        "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.")
    {
    }

    public override void RunActivity()
    {
        Queue<string> promptQueue = MakeShuffledQueue(_prompts);

        Console.WriteLine("List as many responses as you can to the following prompt:");
        Console.WriteLine();
        Console.WriteLine("--- " + promptQueue.Dequeue() + " ---");
        Console.WriteLine();
        Console.Write("You may begin in: ");
        ShowCountdown(5);
        Console.WriteLine();
        Console.WriteLine("Begin!");

        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());
        int itemCount = 0;

        while (DateTime.Now < endTime)
        {
            string item = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(item))
            {
                itemCount++;
            }

            if (DateTime.Now < endTime)
            {
                Console.Write("> ");
            }
        }

        Console.WriteLine();
        Console.WriteLine("You listed " + itemCount + " items.");
    }
}
