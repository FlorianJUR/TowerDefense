using System.Collections.Generic;
using TowerDefenseApp.GameLogic.Enemies;
using TowerDefenseApp.GameLogic.Towers;
using TowerDefenseApp.GameLogic.Towers.Attacks;
using TowerDefenseApp.GameLogic.Towers.Targeting;

namespace TowerDefenseApp.Tests;

public class TowerTests
{
    [Fact]
    public void Tower_Shoots_Only_When_Reloaded_And_The_Enemy_Is_In_Range()
    {
        Tower tower = Helpers.MakeTower(1, 1, Helpers.MakeTowerDefinition(damage: 2));   // reload 1 s, range 3
        Enemy near = Helpers.EnemyAt(2, 1);
        Enemy far = Helpers.EnemyAt(9, 1);
        List<Enemy> enemies = new List<Enemy> { near, far };

        tower.Update(0.5, enemies);                  // not reloaded yet
        Assert.Equal(5.0, near.Health);

        tower.Update(0.6, enemies);                  // reloaded
        Assert.Equal(3.0, near.Health);
        Assert.Equal(5.0, far.Health);               // out of range
    }

    [Fact]
    public void Upgrade_Makes_The_Tower_Stronger_Until_The_Max_Level()
    {
        Tower tower = Helpers.MakeTower(1, 1, Helpers.MakeTowerDefinition(damage: 10, range: 3, reload: 1, maxLevel: 2));

        tower.Upgrade();

        Assert.Equal(2, tower.Level);
        Assert.Equal(12.0, tower.Damage, 5);
        Assert.Equal(3.5, tower.Range, 5);
        Assert.Equal(0.9, tower.Reload, 5);
        Assert.False(tower.CanUpgrade());            // max level reached
    }

    // This test shows a REAL BUG of Tower.SellPrice():
    // 90 * 0.7 = 62.99999999999999 and (int) cuts it to 62.
    // Fix: return (int)System.Math.Round(TotalSpent * 0.7);
    [Fact]
    public void SellPrice_Is_70_Percent_Of_The_Gold_Invested()
    {
        Tower tower = Helpers.MakeTower(1, 1, Helpers.MakeTowerDefinition(cost: 50, upgradeCost: 40));
        Assert.Equal(35, tower.SellPrice());

        tower.Upgrade();                             // 90 gold invested
        Assert.Equal(63, tower.SellPrice());
    }

    [Fact]
    public void Targeting_Strategies_Choose_Different_Enemies()
    {
        Tower tower = Helpers.MakeTower(1, 1);                  // range 3
        Enemy near = Helpers.EnemyAt(2, 1, health: 5);          // distance 1
        Enemy far = Helpers.EnemyAt(3, 1, health: 2);           // distance 2
        Enemy outside = Helpers.EnemyAt(9, 1, health: 1);       // out of range
        List<Enemy> enemies = new List<Enemy> { outside, far, near };

        Assert.Same(near, new ClosestTargeting().Choose(tower, enemies));
        Assert.Same(far, new WeakestTargeting().Choose(tower, enemies));
        Assert.Same(near, new StrongestTargeting().Choose(tower, enemies));
        Assert.Null(new ClosestTargeting().Choose(tower, new List<Enemy> { outside }));
    }

    [Fact]
    public void Changing_The_Strategy_Of_One_Tower_Changes_Its_Target_Only()
    {
        Tower closestTower = Helpers.MakeTower(1, 1, Helpers.MakeTowerDefinition(damage: 2));
        Tower weakestTower = Helpers.MakeTower(1, 1, Helpers.MakeTowerDefinition(damage: 2));
        weakestTower.targeting = new WeakestTargeting();

        Enemy near = Helpers.EnemyAt(2, 1, health: 5);
        Enemy far = Helpers.EnemyAt(3, 1, health: 2);
        List<Enemy> enemies = new List<Enemy> { near, far };

        closestTower.Update(1.0, enemies);
        Assert.Equal(3.0, near.Health);              // closest tower hit the near enemy
        Assert.Equal(2.0, far.Health);

        weakestTower.Update(1.0, enemies);
        Assert.True(far.EnemyDead);                  // weakest tower hit the weakest one
    }

    [Fact]
    public void Area_Attack_Hits_The_Neighbours_And_Slow_Attack_Slows_The_Target()
    {
        Tower areaTower = Helpers.MakeTower(1, 1, Helpers.MakeTowerDefinition(damage: 2, radius: 1.5), new AreaAttack());
        Enemy target = Helpers.EnemyAt(3, 0);
        Enemy neighbour = Helpers.EnemyAt(4, 0);     // distance 1 from the target
        Enemy faraway = Helpers.EnemyAt(6, 0);       // distance 3 from the target

        new AreaAttack().Fire(areaTower, target, new List<Enemy> { target, neighbour, faraway });

        Assert.Equal(3.0, target.Health);
        Assert.Equal(3.0, neighbour.Health);
        Assert.Equal(5.0, faraway.Health);

        Tower slowTower = Helpers.MakeTower(1, 1, Helpers.MakeTowerDefinition(damage: 0, effect: 0.5), new SlowAttack());
        Enemy slowed = Helpers.EnemyAt(2, 0);

        new SlowAttack().Fire(slowTower, slowed, new List<Enemy> { slowed });

        Assert.Equal(1.0, slowed.Speed, 5);          // speed 2 x 0.5
    }
}
