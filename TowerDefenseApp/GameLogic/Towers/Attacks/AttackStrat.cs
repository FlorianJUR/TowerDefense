using System.Collections.Generic;
using TowerDefenseApp.GameLogic.Enemies;

namespace TowerDefenseApp.GameLogic.Towers.Attacks;

public interface AttackStrat
{
    void Fire(Tower tower, Enemy target, List<Enemy> enemies);
}