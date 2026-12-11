using System.Collections.Generic;
using TowerDefenseApp.GameLogic.Enemies;
using TowerDefenseApp.GameLogic.Towers;

namespace TowerDefenseApp.GameLogic.Towers.Targeting;

public class StrongestTargeting : TargetingStrat
{
    public string Name { get { return "Plus fort"; } }

    public Enemy Choose(Tower tower, List<Enemy> enemies)
    {
        Enemy best = null;

        foreach (Enemy enemy in enemies)
        {
            if (tower.InRange(enemy) == false) continue;

            if (best == null || enemy.Health >= best.Health)
            {
                best = enemy;
            }
        }

        return best;
    }
}