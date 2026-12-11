using System.Collections.Generic;
using TowerDefenseApp.GameLogic.Enemies;

namespace TowerDefenseApp.GameLogic.Towers.Attacks;

public class AreaAttack : AttackStrat
{
    public void Fire(Tower tower, Enemy target, List<Enemy> enemies)
    {
        foreach (Enemy enemy in enemies)
        {
            double dx = enemy.X - target.X;
            double dy = enemy.Y - target.Y;
            double distance = System.Math.Sqrt(dx * dx + dy * dy);

            if (distance <= tower.Radius)
            {
                enemy.TakeDamage(tower.Damage);
            }
        }
    }
}