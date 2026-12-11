using System.Collections.Generic;
using TowerDefenseApp.GameLogic.Enemies;
using TowerDefenseApp.GameLogic.Towers;

namespace TowerDefenseApp.GameLogic.Towers.Targeting;

public interface TargetingStrat
{
    string Name { get; }
    Enemy Choose(Tower tower, List<Enemy> enemies);
}