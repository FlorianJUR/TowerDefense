using System;
using TowerDefenseApp.GameLogic.Enemies;
using TowerDefenseApp.GameLogic.Engine;
using TowerDefenseApp.GameLogic.Towers;

namespace TowerDefenseApp.Tests;

// Tests of the whole game logic without any window.
// Map used: row 0 = "S..X" (the road), row 1 = "BBBB" (buildable tiles).
public class GameEngineTests
{
    [Fact]
    public void Factories_Create_Objects_From_The_Json_Data_And_Refuse_Unknown_Types()
    {
        string folder = Helpers.NewTempFolder();
        string enemiesPath = Helpers.WriteEnemyFile(folder, Helpers.MakeEnemyDefinition(health: 15, speed: 1, reward: 40));
        string towersPath = Helpers.WriteTowerFile(folder, Helpers.MakeTowerDefinition(cost: 80, range: 4));

        EnemyFactory enemyFactory = new EnemyFactory(enemiesPath, Helpers.StraightPath());
        Enemy enemy = enemyFactory.Create("normal");
        Assert.Equal(15.0, enemy.Health);
        Assert.Equal(40, enemy.GoldReward);
        Assert.Throws<Exception>(() => enemyFactory.Create("dragon"));

        TowerFactory towerFactory = new TowerFactory(towersPath);
        Tower tower = towerFactory.Create("basic", 2, 5);
        Assert.Equal(80, tower.Cost);
        Assert.Equal(5, tower.Column);
        Assert.Throws<Exception>(() => towerFactory.Create("laser", 0, 0));
    }

    [Fact]
    public void Towers_Can_Only_Be_Built_On_Free_Buildable_Tiles_And_Cost_Gold()
    {
        GameEngine engine = Helpers.CreateEngine(enemyCount: 1, spawnDelay: 1);

        Assert.True(engine.CanBuild(1, 1));
        Assert.False(engine.CanBuild(0, 1));         // road
        Assert.False(engine.CanBuild(0, 3));         // base

        engine.BuildTower("basic", 1, 1);

        Assert.Equal(50, engine.Wallet.Gold);        // 100 - 50
        Assert.False(engine.CanBuild(1, 1));         // tile already used

        engine.BuildTower("basic", 1, 2);            // gold = 0
        Assert.False(engine.CanAffordTower("basic"));
    }

    [Fact]
    public void Upgrade_Costs_Gold_And_Sell_Gives_70_Percent_Back()
    {
        GameEngine engine = Helpers.CreateEngine(1, 1);
        Tower tower = engine.BuildTower("basic", 1, 1);     // gold 50

        Assert.True(engine.CanAffordUpgrade(tower));
        engine.UpgradeTower(tower);
        Assert.Equal(2, tower.Level);
        Assert.Equal(10, engine.Wallet.Gold);               // 50 - 40

        engine.SellTower(tower);                            // invested 90 -> 63 back
        Assert.Equal(0, engine.Towers.Count);
        Assert.Equal(73, engine.Wallet.Gold);               // 10 + 63
    }

    [Fact]
    public void Killing_The_Last_Enemy_Gives_Its_Reward_And_Wins_The_Game()
    {
        GameEngine engine = Helpers.CreateEngine(enemyCount: 1, spawnDelay: 0.1);
        engine.BuildTower("basic", 1, 1);                   // gold 50

        Helpers.RunUntilOver(engine);

        Assert.Equal(GameState.Won, engine.State);
        Assert.Equal(70, engine.Wallet.Gold);               // 50 + reward 20
        Assert.Equal(100.0, engine.gamebase.Health);
        Assert.Equal(0, engine.Enemies.Count);
    }

    [Fact]
    public void Enemies_Reaching_The_Base_Destroy_It_And_The_Game_Is_Lost()
    {
        // no tower: 10 enemies x 10 damage = the whole base
        GameEngine engine = Helpers.CreateEngine(enemyCount: 10, spawnDelay: 0.1);

        Helpers.RunUntilOver(engine);

        Assert.Equal(GameState.Lost, engine.State);
        Assert.True(engine.gamebase.IsDestroyed);

        double timeAtTheEnd = engine.time;
        engine.Update(1.0);
        Assert.Equal(timeAtTheEnd, engine.time);            // the game does not move after the end
    }
}
