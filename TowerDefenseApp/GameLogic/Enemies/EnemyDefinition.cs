using System.Collections.Generic;

namespace TowerDefenseApp.GameLogic.Enemies;

public class EnemyDefinition
{
    public string type { get; set; } = "normal";
    public double health { get; set; }
    public double speed { get; set; }
    public int reward { get; set; }
    public double damage { get; set; }
    public string color { get; set; } = "Black";
    public double size { get; set; } = 20;
    public bool immuneToSlow { get; set; }
    public string movement { get; set; } = "path";
}

public class EnemyData
{
    public List<EnemyDefinition> enemies { get; set; } = new List<EnemyDefinition>();
}