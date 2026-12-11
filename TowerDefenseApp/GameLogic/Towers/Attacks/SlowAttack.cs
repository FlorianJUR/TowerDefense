using System.Collections.Generic;
using TowerDefenseApp.GameLogic.Enemies;

namespace TowerDefenseApp.GameLogic.Towers.Attacks;

public class SlowAttack : AttackStrat
{
    public void Fire(Tower tower, Enemy target, List<Enemy> enemies)
    {
        target.TakeDamage(tower.Damage);
        target.Slow(tower.Effect, 5.0);   // slow time
    }
}