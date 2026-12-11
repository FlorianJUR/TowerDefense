using System.Collections.Generic;
using TowerDefenseApp.GameLogic.Enemies;
using TowerDefenseApp.GameLogic.Towers;

namespace TowerDefenseApp.GameLogic.Towers.Targeting;

public class ClosestTargeting : TargetingStrat
{
    public string Name { get { return "Proche"; } }

    public Enemy Choose(Tower tower, List<Enemy> enemies)
    {
        Enemy best = null;
        double bestDistance = 0;

        foreach (Enemy enemy in enemies)
        {
            if (tower.InRange(enemy) == false) continue;

            double distance = tower.DistanceTo(enemy);
            if (best == null || distance < bestDistance)
            {
                best = enemy;
                bestDistance = distance;
            }
        }

        return best;
    }
}