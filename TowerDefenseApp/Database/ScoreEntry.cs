namespace TowerDefenseApp.Database;

public class ScoreEntry
{
    public int Wave { get; set; }
    public string Result { get; set; } = "";
    public int GoldSpent { get; set; }
    public string Date { get; set; } = "";
}