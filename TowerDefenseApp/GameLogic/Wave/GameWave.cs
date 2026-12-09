using System.Collections.Generic;

namespace TowerDefenseApp.GameLogic.Waves;

public class WaveInfo
{
    public int count { get; set; }
    public double delay { get; set; }
    public int health { get; set; }
}

public class WaveData
{
    public List<WaveInfo> waves { get; set; } = new List<WaveInfo>();
}