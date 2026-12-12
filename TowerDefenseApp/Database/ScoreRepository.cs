using System.Collections.Generic;

namespace TowerDefenseApp.Database;

public interface ScoreRepository
{
    List<ScoreEntry> Load();
    void Add(ScoreEntry entryScore);
}