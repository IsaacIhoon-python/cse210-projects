using System;
using System.Collections.Generic;
using System.IO;

public class Journal
{
    private List<Entry> _entries = new List<Entry>();

    public void AddEntry(Entry entry)
    {
        _entries.Add(entry);
    }

    public void Display()
    {
        if (_entries.Count == 0)
        {
            Console.WriteLine("Your journal is empty.");
            return;
        }

        foreach (Entry entry in _entries)
        {
            entry.Display();
        }
    }

    public void Save(string filename)
    {
        using (StreamWriter writer = new StreamWriter(filename))
        {
            foreach (Entry entry in _entries)
            {
                string safePrompt = entry._prompt.Replace("|", "/");
                string safeResponse = entry._response.Replace("|", "/");
                writer.WriteLine($"{entry._date:O}|{safePrompt}|{safeResponse}");
            }
        }
    }

    public bool Load(string filename)
    {
        if (string.IsNullOrWhiteSpace(filename) || !File.Exists(filename))
            return false;

        _entries.Clear();

        string[] lines = File.ReadAllLines(filename);
        foreach (string line in lines)
        {
            string[] parts = line.Split('|', 3);
            if (parts.Length == 3 && DateTime.TryParse(parts[0], out DateTime parsedDate))
            {
                Entry entry = new Entry(parts[1], parts[2]);
                entry._date = parsedDate;
                _entries.Add(entry);
            }
        }

        return true;
    }
}