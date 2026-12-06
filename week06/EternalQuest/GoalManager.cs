using System;
using System.Collections.Generic;
using System.IO;

class GoalManager
{
    private readonly List<Goal> _goals = new List<Goal>();
    private int _score;
    private const string SaveFileName = "goals.txt";

    public void Run()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine($"You have {_score} points.");
            Console.WriteLine($"Level: {GetLevel()}");
            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");

            switch (Console.ReadLine())
            {
                case "1":
                    CreateGoal();
                    break;
                case "2":
                    ListGoals();
                    break;
                case "3":
                    SaveGoals();
                    break;
                case "4":
                    LoadGoals();
                    break;
                case "5":
                    RecordEvent();
                    break;
                case "6":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Please enter a number from 1 to 6.");
                    break;
            }
        }
    }

    // Creative extra: every 500 points advances the user to a new level.
    private int GetLevel()
    {
        return (_score / 500) + 1;
    }

    private void CreateGoal()
    {
        Console.WriteLine("The types of goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.Write("Which type of goal would you like to create? ");

        string goalType = Console.ReadLine();
        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine();
        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine();
        Console.Write("What is the amount of points associated with this goal? ");
        int points = ReadPositiveNumber();

        if (goalType == "1")
        {
            _goals.Add(new SimpleGoal(name, description, points));
        }
        else if (goalType == "2")
        {
            _goals.Add(new EternalGoal(name, description, points));
        }
        else if (goalType == "3")
        {
            Console.Write("How many times does this goal need to be accomplished? ");
            int targetCount = ReadPositiveNumber();
            Console.Write("What is the bonus for accomplishing it that many times? ");
            int bonus = ReadNonNegativeNumber();
            _goals.Add(new ChecklistGoal(name, description, points, targetCount, bonus));
        }
        else
        {
            Console.WriteLine("Invalid goal type.");
        }
    }

    private void ListGoals()
    {
        Console.WriteLine("The goals are:");
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals have been created.");
            return;
        }

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    private void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("There are no goals to record.");
            return;
        }

        ListGoals();
        Console.Write("Which goal did you accomplish? ");

        if (!int.TryParse(Console.ReadLine(), out int choice) ||
            choice < 1 || choice > _goals.Count)
        {
            Console.WriteLine("Invalid goal selection.");
            return;
        }

        Goal goal = _goals[choice - 1];
        if (goal.IsComplete())
        {
            Console.WriteLine("That goal is already complete.");
            return;
        }

        int previousLevel = GetLevel();
        int earnedPoints = goal.RecordEvent();
        _score += earnedPoints;

        Console.WriteLine($"Congratulations! You have earned {earnedPoints} points!");
        Console.WriteLine($"You now have {_score} points.");

        int currentLevel = GetLevel();
        if (currentLevel > previousLevel)
        {
            Console.WriteLine($"Level up! You reached level {currentLevel}!");
        }
    }

    private void SaveGoals()
    {
        using (StreamWriter outputFile = new StreamWriter(SaveFileName))
        {
            outputFile.WriteLine(_score);
            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }

        Console.WriteLine($"Goals saved to {SaveFileName}.");
    }

    private void LoadGoals()
    {
        if (!File.Exists(SaveFileName))
        {
            Console.WriteLine($"No save file named {SaveFileName} exists.");
            return;
        }

        string[] lines = File.ReadAllLines(SaveFileName);
        if (lines.Length == 0)
        {
            Console.WriteLine("The save file is empty.");
            return;
        }

        _goals.Clear();
        _score = int.TryParse(lines[0], out int score) ? score : 0;

        for (int i = 1; i < lines.Length; i++)
        {
            try
            {
                string line = lines[i];
                if (line.StartsWith("SimpleGoal:", StringComparison.Ordinal))
                {
                    string[] parts = line.Substring("SimpleGoal:".Length).Split('|');
                    _goals.Add(new SimpleGoal(parts[0], parts[1], int.Parse(parts[2]), bool.Parse(parts[3])));
                }
                else if (line.StartsWith("EternalGoal:", StringComparison.Ordinal))
                {
                    string[] parts = line.Substring("EternalGoal:".Length).Split('|');
                    _goals.Add(new EternalGoal(parts[0], parts[1], int.Parse(parts[2])));
                }
                else if (line.StartsWith("ChecklistGoal:", StringComparison.Ordinal))
                {
                    string[] parts = line.Substring("ChecklistGoal:".Length).Split('|');
                    _goals.Add(new ChecklistGoal(
                        parts[0], parts[1], int.Parse(parts[2]),
                        int.Parse(parts[3]), int.Parse(parts[4]), int.Parse(parts[5])));
                }
            }
            catch (Exception)
            {
                Console.WriteLine($"Skipping invalid save entry on line {i + 1}.");
            }
        }

        Console.WriteLine("Goals loaded.");
    }

    private int ReadPositiveNumber()
    {
        int number;
        while (!int.TryParse(Console.ReadLine(), out number) || number <= 0)
        {
            Console.Write("Please enter a positive whole number: ");
        }
        return number;
    }

    private int ReadNonNegativeNumber()
    {
        int number;
        while (!int.TryParse(Console.ReadLine(), out number) || number < 0)
        {
            Console.Write("Please enter a whole number of zero or more: ");
        }
        return number;
    }
}
