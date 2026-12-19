using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using TowerDefenseApp.GameLogic.Enemies.Movement;
using TowerDefenseApp.Models;

namespace TowerDefenseApp.GameLogic.Enemies;

public class EnemyFactory
{
    private Dictionary<string, EnemyDefinition> definitions = new Dictionary<string, EnemyDefinition>();

    private Dictionary<string, MovementStrat> movements = new Dictionary<string, MovementStrat>()
    {
        { "path", new PathMovement() },
        { "flying", new FlyingMovement() }
    };

    private List<Tile> path;

    public EnemyFactory(string filepath, List<Tile> path)
    {
        this.path = path;

        string json = File.ReadAllText(filepath);
        EnemyData? data = JsonSerializer.Deserialize<EnemyData>(json);

        if (data == null)
        {
            throw new System.Exception("Enemies impossible to read at: " + filepath);
        }

        foreach (EnemyDefinition definition in data.enemies)
        {
            definitions[definition.type] = definition;
        }
    }

    public Enemy Create(string type)
    {
        if (definitions.ContainsKey(type) == false)
        {
            throw new System.Exception("Unknown enemy type: " + type);
        }

        EnemyDefinition definition = definitions[type];

        if (movements.ContainsKey(definition.movement) == false)
        {
            throw new System.Exception("Unknown movement: " + definition.movement);
        }

        return new Enemy(path, definition, movements[definition.movement]);
    }
}