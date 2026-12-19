using TowerDefenseApp.GameLogic.Enemies;

namespace TowerDefenseApp.Tests;

public class EnemyTests
{
    [Fact]
    public void TakeDamage_Kills_The_Enemy_And_Health_Never_Goes_Below_Zero()
    {
        Enemy enemy = Helpers.MakeEnemy(Helpers.StraightPath());   // health 5

        enemy.TakeDamage(2);
        Assert.Equal(3.0, enemy.Health);
        Assert.False(enemy.EnemyDead);

        enemy.TakeDamage(100);
        Assert.Equal(0.0, enemy.Health);
        Assert.True(enemy.EnemyDead);
    }

    [Fact]
    public void Enemy_Follows_The_Path_To_The_Base_At_Speed_Times_DeltaTime()
    {
        Enemy enemy = Helpers.MakeEnemy(Helpers.StraightPath());   // speed 2, 6 tiles

        enemy.Update(0.1);
        Assert.Equal(0.2, enemy.X, 5);                             // 2 x 0.1

        for (int i = 0; i < 100 && enemy.ReachedBase == false; i++)
        {
            enemy.Update(0.1);
        }

        Assert.True(enemy.ReachedBase);
        Assert.Equal(6.0, enemy.X, 5);
    }

    [Fact]
    public void Slow_Reduces_The_Speed_Then_It_Comes_Back_And_A_Boss_Is_Immune()
    {
        Enemy enemy = Helpers.MakeEnemy(Helpers.StraightPath());   // speed 2
        enemy.Slow(0.5, 1.0);
        Assert.Equal(1.0, enemy.Speed, 5);

        enemy.Update(0.6);
        enemy.Update(0.6);                                          // 1.2 s passed
        Assert.Equal(2.0, enemy.Speed, 5);

        Enemy boss = Helpers.MakeEnemy(Helpers.StraightPath(), Helpers.MakeEnemyDefinition(immuneToSlow: true));
        boss.Slow(0.5, 1.0);
        Assert.Equal(2.0, boss.Speed, 5);
    }
}
