using System.Collections.Generic;
using TowerDefenseApp.GameLogic.Enemies;

namespace TowerDefenseApp.GameLogic.Towers.Attacks;

public class SingleAttack : AttackStrat
{
    public void Fire(Tower tower, Enemy target, List<Enemy> enemies)
    {
        target.TakeDamage(tower.Damage);
    }
}