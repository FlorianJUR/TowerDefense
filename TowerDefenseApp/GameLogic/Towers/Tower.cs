using TowerDefenseApp.GameLogic.Enemies;
using System.Collections.Generic;
using TowerDefenseApp.GameLogic.Targeting;

namespace TowerDefenseApp.GameLogic.Towers;

public class Tower
{
    public int Cost = 50; // default cost of a tower
    public int Row;
    public int Column;

    public int Range = 3;
    public int Damage = 1;
    public int Reload = 1; // s

    public TargetingStrat targeting = new ClosestTargeting();

    private double timer = 0;

    public Tower(int row, int column){
        Row = row;
        Column = column;
    }

    public void Update(double deltaTime, List<Enemy> enemies)
    {
        timer = timer + deltaTime;

        if (timer < Reload) return;

        Enemy target = targeting.Choose(this, enemies);

        if (target != null)
        {
            target.TakeDamage(Damage);
            timer = 0;
        }
    }

    public double DistanceTo(Enemy enemy)
    {
        double dx = enemy.X - Column;
        double dy = enemy.Y - Row;
        return System.Math.Sqrt(dx * dx + dy * dy);
    }

    // return true if the distance is within the range
    public bool InRange(Enemy enemy)
    {
        return DistanceTo(enemy) <= Range;
    }
}