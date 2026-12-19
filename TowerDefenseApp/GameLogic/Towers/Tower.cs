using TowerDefenseApp.GameLogic.Enemies;
using System.Collections.Generic;
using TowerDefenseApp.GameLogic.Towers.Attacks;
using TowerDefenseApp.GameLogic.Towers.Targeting;
using System;

namespace TowerDefenseApp.GameLogic.Towers;

public class Tower
{
    public int Row;
    public int Column;

    public string Type;
    public int Cost;
    public double Range;
    public double Damage;
    public double Reload;
    public string Color;
    public double Effect;
    public double Radius;
    public int Level = 1;
    public int MaxLevel;
    public int UpgradeCost;
    public int TotalSpent;

    public TargetingStrat targeting = new ClosestTargeting();

    private double timer = 0;
    private AttackStrat attack;

    public Tower(int row, int column, TowerDefinition definition, AttackStrat attack)
    {
        Row = row;
        Column = column;
        this.attack = attack;

        Type = definition.type;
        Cost = definition.cost;
        Range = definition.range;
        Damage = definition.damage;
        Reload = definition.reload;
        Color = definition.color;
        Effect = definition.effect;
        Radius = definition.radius;
        MaxLevel = definition.maxLevel;
        UpgradeCost = definition.upgradeCost;
        TotalSpent = definition.cost;
    }

    public void Update(double deltaTime, List<Enemy> enemies)
    {
        timer = timer + deltaTime;

        if (timer < Reload) return;

        Enemy target = targeting.Choose(this, enemies);

        if (target != null)
        {
            attack.Fire(this, target, enemies);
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

    public bool CanUpgrade()
    {
        return Level < MaxLevel;
    }

    public void Upgrade()
    {
        Level = Level + 1;
        TotalSpent = TotalSpent + UpgradeCost;

        Damage = Damage * 1.2;
        Range = Range + 0.5;
        Reload = Reload * 0.9;
    }

    // 70% of invested gold
    public int SellPrice()
    {
        return (int)System.Math.Round(TotalSpent * 0.7);
    }

}