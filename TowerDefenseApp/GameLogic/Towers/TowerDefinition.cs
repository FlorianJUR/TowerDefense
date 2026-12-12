using System.Collections.Generic;

namespace TowerDefenseApp.GameLogic.Towers;

public class TowerDefinition
{
    public string type { get; set; } = "basic";
    public string attack { get; set; } = "single";
    public int cost { get; set; }
    public double range { get; set; }
    public double damage { get; set; }
    public double reload { get; set; }
    public string color { get; set; } = "Purple";
    public double effect { get; set; }
    public double radius { get; set; }
    public int upgradeCost { get; set; }
    public int maxLevel { get; set; }
}

public class TowerData
{
    public List<TowerDefinition> towers { get; set; } = new List<TowerDefinition>();
}