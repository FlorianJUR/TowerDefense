using System.Collections.Generic;

namespace TowerDefenseApp.Database;

public interface IScoreRepository
{
    List<ScoreEntry> Load();
    void Add(ScoreEntry entryScore);
}