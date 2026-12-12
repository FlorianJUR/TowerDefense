using System.Collections.Generic;
using TowerDefenseApp.GameLogic.Base;
using TowerDefenseApp.GameLogic.Enemies;
using TowerDefenseApp.GameLogic.Maps;
using TowerDefenseApp.Models;
using TowerDefenseApp.GameLogic.Towers;
using TowerDefenseApp.GameLogic.Economy;
using TowerDefenseApp.GameLogic.Waves;
using TowerDefenseApp.GameLogic.Towers.Targeting;

namespace TowerDefenseApp.GameLogic.Engine;

public class GameEngine
{
    public double time = 0;

    public GameState State = GameState.Playing;
    public Enemy Enemy;
    public List<Enemy> Enemies = new List<Enemy>();
    public Wave Wave;
    public List<Tower> Towers = new List<Tower>();
    public GameBase gamebase = new GameBase();
    public Wallet Wallet = new Wallet();
    private List<Tile> path;

    private GameMap map;
    private EnemyFactory enemyFactory;
    private TowerFactory towerFactory;

    public GameEngine(GameMap map, WaveData waves, EnemyFactory enemyFactory, TowerFactory towerFactory)
    {
        this.map = map;
        this.enemyFactory = enemyFactory;
        this.towerFactory = towerFactory;
        path = map.GetPath();
        Wave = new Wave(waves);
    }

    // call update every tick
    public void Update(double deltaTime)
    {
        if (State != GameState.Playing) return;

        time = time + deltaTime;

        string type = Wave.Update(deltaTime);
        if (type != null)
        {
            Enemies.Add(enemyFactory.Create(type));
        }

        foreach (Enemy enemy in Enemies)
        {
            enemy.Update(deltaTime);
        }

        foreach (Tower tower in Towers)
        {
            tower.Update(deltaTime, Enemies);
        }

        //remove dead enemies or if the base is reached
        for (int i = Enemies.Count - 1; i >= 0; i--) // go from the end to the start
        {
            Enemy enemy = Enemies[i];

            if (enemy.EnemyDead)
            {
                Wallet.Earn(enemy.GoldReward);
                Enemies.RemoveAt(i);
            }
            else if (enemy.ReachedBase)
            {
                gamebase.TakeDamage(enemy.Damage);
                Enemies.RemoveAt(i);
            }
        }
        CheckEnd();
    }

    public bool CanBuild(int row, int column)
    {
        Tile tile = map.GetTile(row, column);
        if (tile == null) return false;
        
        if (tile.Type != TileType.Buildable)
        {
            return false;
        }
        foreach (Tower tower in Towers)
        {
            if (tower.Row == row && tower.Column == column)
            {
                return false;
            }
        }
        return true;
    }

    public bool CanAffordTower(string type)
    {
        return Wallet.CanAfford(towerFactory.GetCost(type));
    }
    
    public Tower GetTower(int row, int column)
    {
        foreach (Tower tower in Towers)
        {
            if (tower.Row == row && tower.Column == column) return tower;
        }
        return null;
    }

    public Tower BuildTower(string type, int row, int column)
    {
        Tower newTower = towerFactory.Create(type, row, column);
        Wallet.Spend(newTower.Cost);
        Towers.Add(newTower);
        return newTower;
    }

    private void CheckEnd()
    {
        // defeat
        if (gamebase.IsDestroyed)
        {
            State = GameState.Lost;
            return;
        }

        // victory
        if (Wave.AllSpawned && Enemies.Count == 0)
        {
            State = GameState.Won;
        }
    }

    public bool CanAffordUpgrade(Tower tower)
    {
        return tower.CanUpgrade() && Wallet.CanAfford(tower.UpgradeCost);
    }

    public void UpgradeTower(Tower tower)
    {
        Wallet.Spend(tower.UpgradeCost);
        tower.Upgrade();
    }

    public void SellTower(Tower tower)
    {
        Wallet.Earn(tower.SellPrice());
        Towers.Remove(tower);
    }

}

