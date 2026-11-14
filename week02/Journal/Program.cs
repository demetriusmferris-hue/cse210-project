using System.Text.Json;

// Exceeds the core requirements by using JSON storage, which safely preserves commas and quotation marks in entries.
class Program
{
    static void Main(string[] args)
    {
        Journal journal = new Journal();
        PromptGenerator promptGenerator = new PromptGenerator();
        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine();
            Console.WriteLine("Welcome to the Journal Program!");
            Console.WriteLine("Please select one of the following choices:");
            Console.WriteLine("1. Write");
            Console.WriteLine("2. Display");
            Console.WriteLine("3. Load");
            Console.WriteLine("4. Save");
            Console.WriteLine("5. Quit");
            Console.Write("What would you like to do? ");

            string choice = Console.ReadLine();
            if (choice == null)
            {
                break;
            }

            switch (choice)
            {
                case "1":
                    WriteEntry(journal, promptGenerator);
                    break;
                case "2":
                    journal.DisplayEntries();
                    break;
                case "3":
                    LoadJournal(journal);
                    break;
                case "4":
                    SaveJournal(journal);
                    break;
                case "5":
                    isRunning = false;
                    break;
                default:
                    Console.WriteLine("Please enter a number from 1 to 5.");
                    break;
            }
        }
    }

    private static void WriteEntry(Journal journal, PromptGenerator promptGenerator)
    {
        string prompt = promptGenerator.GetRandomPrompt();
        Console.WriteLine(prompt);
        Console.Write("> ");
        string response = Console.ReadLine();

        if (response == null)
        {
            Console.WriteLine("No response was received. The entry was not added.");
            return;
        }

        Entry entry = new Entry
        {
            Date = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
            Prompt = prompt,
            Response = response
        };
        journal.AddEntry(entry);
        Console.WriteLine("Your entry has been added.");
    }

    private static void SaveJournal(Journal journal)
    {
        Console.Write("Enter a filename: ");
        string filename = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(filename))
        {
            Console.WriteLine("A filename is required.");
            return;
        }

        try
        {
            journal.SaveToFile(filename);
            Console.WriteLine("Journal saved.");
        }
        catch (IOException exception)
        {
            Console.WriteLine($"Unable to save the journal: {exception.Message}");
        }
        catch (UnauthorizedAccessException exception)
        {
            Console.WriteLine($"Unable to save the journal: {exception.Message}");
        }
        catch (ArgumentException exception)
        {
            Console.WriteLine($"Unable to save the journal: {exception.Message}");
        }
        catch (NotSupportedException exception)
        {
            Console.WriteLine($"Unable to save the journal: {exception.Message}");
        }
    }

    private static void LoadJournal(Journal journal)
    {
        Console.Write("Enter a filename: ");
        string filename = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(filename))
        {
            Console.WriteLine("A filename is required.");
            return;
        }

        try
        {
            journal.LoadFromFile(filename);
            Console.WriteLine("Journal loaded.");
        }
        catch (IOException exception)
        {
            Console.WriteLine($"Unable to load the journal: {exception.Message}");
        }
        catch (UnauthorizedAccessException exception)
        {
            Console.WriteLine($"Unable to load the journal: {exception.Message}");
        }
        catch (ArgumentException exception)
        {
            Console.WriteLine($"Unable to load the journal: {exception.Message}");
        }
        catch (NotSupportedException exception)
        {
            Console.WriteLine($"Unable to load the journal: {exception.Message}");
        }
        catch (InvalidDataException exception)
        {
            Console.WriteLine($"The file is not a valid journal: {exception.Message}");
        }
        catch (JsonException exception)
        {
            Console.WriteLine($"The file is not a valid journal: {exception.Message}");
        }
    }
}
