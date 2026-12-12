using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace TowerDefenseApp.Database;

public class JsonScoreRepository : IScoreRepository
{
    private string filepath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "TowerDefenseApp", "scores.json");

    // reads the saved scores
    public List<ScoreEntry> Load()
    {
        if (File.Exists(filepath) == false)
        {
            return new List<ScoreEntry>();
        }

        string json = File.ReadAllText(filepath);
        List<ScoreEntry> scores = JsonSerializer.Deserialize<List<ScoreEntry>>(json);

        if (scores == null)
        {
            return new List<ScoreEntry>();
        }

        return scores;
    }

    // adds a score, saves the file
    public void Add(ScoreEntry entry)
    {
        List<ScoreEntry> scores = Load();
        scores.Add(entry);

        scores.Sort(Compare);

        Directory.CreateDirectory(Path.GetDirectoryName(filepath));
        File.WriteAllText(filepath, JsonSerializer.Serialize(scores));
    }

    private int Compare(ScoreEntry a, ScoreEntry b)
    {
        if (a.Wave != b.Wave) return b.Wave - a.Wave;
        return a.GoldSpent - b.GoldSpent;
    }
}