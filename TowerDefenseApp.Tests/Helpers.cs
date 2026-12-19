using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using TowerDefenseApp.GameLogic.Engine;
using TowerDefenseApp.GameLogic.Enemies;
using TowerDefenseApp.GameLogic.Maps;
using TowerDefenseApp.GameLogic.Towers;
using TowerDefenseApp.GameLogic.Towers.Attacks;
using TowerDefenseApp.GameLogic.Waves;
using TowerDefenseApp.Models;
using TowerDefenseApp.GameLogic.Enemies.Movement;

namespace TowerDefenseApp.Tests;

// Small tools shared by all the tests.
public static class Helpers
{
    // Builds a map from text rows: S spawn, . track, X base, B buildable
    public static GameMap BuildMap(params string[] rows)
    {
        GameMap map = new GameMap();

        for (int r = 0; r < rows.Length; r++)
        {
            for (int c = 0; c < rows[r].Length; c++)
            {
                map.tiles.Add(new Tile(r, c, (TileType)rows[r][c]));
            }
        }

        return map;
    }

    // A straight path of 7 tiles: (0,0) to (0,6)
    public static List<Tile> StraightPath()
    {
        return BuildMap("S.....X").GetPath();
    }

    public static EnemyDefinition MakeEnemyDefinition(double health = 5, double speed = 2,
        int reward = 20, double damage = 10, bool immuneToSlow = false)
    {
        EnemyDefinition definition = new EnemyDefinition();
        definition.type = "normal";
        definition.health = health;
        definition.speed = speed;
        definition.reward = reward;
        definition.damage = damage;
        definition.immuneToSlow = immuneToSlow;
        return definition;
    }

    // THE ONLY place where "new Enemy(...)" is written
    public static Enemy MakeEnemy(List<Tile> path, EnemyDefinition definition = null)
    {
        if (definition == null) definition = MakeEnemyDefinition();
        return new Enemy(path, definition, new PathMovement());;
    }

    // An enemy placed at a given position (in tiles)
    public static Enemy EnemyAt(double x, double y, double health = 5)
    {
        Enemy enemy = MakeEnemy(StraightPath());
        enemy.X = x;
        enemy.Y = y;
        enemy.Health = health;
        return enemy;
    }

    public static TowerDefinition MakeTowerDefinition(double damage = 10, double range = 3,
        double reload = 1, int cost = 50, int upgradeCost = 40, int maxLevel = 3,
        string attack = "single", double effect = 0.5, double radius = 1.5)
    {
        TowerDefinition definition = new TowerDefinition();
        definition.type = "basic";
        definition.attack = attack;
        definition.cost = cost;
        definition.range = range;
        definition.damage = damage;
        definition.reload = reload;
        definition.effect = effect;
        definition.radius = radius;
        definition.upgradeCost = upgradeCost;
        definition.maxLevel = maxLevel;
        return definition;
    }

    public static Tower MakeTower(int row, int column, TowerDefinition definition = null,
        AttackStrat attack = null)
    {
        if (definition == null) definition = MakeTowerDefinition();
        if (attack == null) attack = new SingleAttack();
        return new Tower(row, column, definition, attack);
    }

    // WaveData with one group per wave: (type, count, delay)
    public static WaveData MakeWaves(double waveDelay, params (string type, int count, double delay)[] groups)
    {
        WaveData data = new WaveData();
        data.waveDelay = waveDelay;

        foreach ((string type, int count, double delay) group in groups)
        {
            WaveInfo wave = new WaveInfo();
            GroupInfo info = new GroupInfo();
            info.type = group.type;
            info.count = group.count;
            info.delay = group.delay;
            wave.enemies.Add(info);
            data.waves.Add(wave);
        }

        return data;
    }

    public static string NewTempFolder()
    {
        string folder = Path.Combine(Path.GetTempPath(), "td_tests_" + Guid.NewGuid());
        Directory.CreateDirectory(folder);
        return folder;
    }

    public static string WriteEnemyFile(string folder, EnemyDefinition definition)
    {
        EnemyData data = new EnemyData();
        data.enemies.Add(definition);

        string filepath = Path.Combine(folder, "enemies.json");
        File.WriteAllText(filepath, JsonSerializer.Serialize(data));
        return filepath;
    }

    public static string WriteTowerFile(string folder, TowerDefinition definition)
    {
        TowerData data = new TowerData();
        data.towers.Add(definition);

        string filepath = Path.Combine(folder, "towers.json");
        File.WriteAllText(filepath, JsonSerializer.Serialize(data));
        return filepath;
    }

    // A complete engine on the map "S..X" / "BBBB".
    // Buildable tiles are the 4 tiles of row 1, the road is row 0.
    // The enemies are "normal" enemies, the tower type is "basic".
    public static GameEngine CreateEngine(int enemyCount, double spawnDelay,
        double enemyHealth = 5, double enemyDamage = 10)
    {
        string folder = NewTempFolder();
        GameMap map = BuildMap("S..X", "BBBB");

        string enemiesPath = WriteEnemyFile(folder, MakeEnemyDefinition(health: enemyHealth, damage: enemyDamage));
        string towersPath = WriteTowerFile(folder, MakeTowerDefinition());

        EnemyFactory enemyFactory = new EnemyFactory(enemiesPath, map.GetPath());
        TowerFactory towerFactory = new TowerFactory(towersPath);
        WaveData waves = MakeWaves(5, ("normal", enemyCount, spawnDelay));

        return new GameEngine(map, waves, enemyFactory, towerFactory);
    }

    // Runs the game until it is over (or until maxTicks)
    public static void RunUntilOver(GameEngine engine, double deltaTime = 0.05, int maxTicks = 2000)
    {
        for (int i = 0; i < maxTicks; i++)
        {
            if (engine.State != GameState.Playing) return;
            engine.Update(deltaTime);
        }
    }
}
