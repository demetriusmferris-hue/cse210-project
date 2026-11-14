using System.Text.Json;

class Journal
{
    private readonly List<Entry> _entries = new List<Entry>();

    public void AddEntry(Entry entry)
    {
        _entries.Add(entry);
    }

    public void DisplayEntries()
    {
        if (_entries.Count == 0)
        {
            Console.WriteLine("Your journal is empty.");
            return;
        }

        foreach (Entry entry in _entries)
        {
            entry.Display();
            Console.WriteLine();
        }
    }

    public void SaveToFile(string filename)
    {
        string json = JsonSerializer.Serialize(_entries, new JsonSerializerOptions
        {
            WriteIndented = true
        });
        File.WriteAllText(filename, json);
    }

    public void LoadFromFile(string filename)
    {
        string json = File.ReadAllText(filename);
        List<Entry> loadedEntries = JsonSerializer.Deserialize<List<Entry>>(json);

        if (loadedEntries == null)
        {
            throw new InvalidDataException("The file does not contain a journal.");
        }

        foreach (Entry entry in loadedEntries)
        {
            if (entry == null ||
                string.IsNullOrWhiteSpace(entry.Date) ||
                string.IsNullOrWhiteSpace(entry.Prompt) ||
                entry.Response == null)
            {
                throw new InvalidDataException("The file contains an incomplete journal entry.");
            }
        }

        _entries.Clear();
        _entries.AddRange(loadedEntries);
    }
}
