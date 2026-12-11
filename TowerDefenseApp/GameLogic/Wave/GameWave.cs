using System.Collections.Generic;

namespace TowerDefenseApp.GameLogic.Waves;

public class GroupInfo
{
    public string type { get; set; } = "normal";
    public int count { get; set; }
    public double delay { get; set; }
}

public class WaveInfo
{
    public List<GroupInfo> enemies { get; set; } = new List<GroupInfo>();
}

public class WaveData
{
    public double waveDelay { get; set; } = 5;
    public List<WaveInfo> waves { get; set; } = new List<WaveInfo>();
}