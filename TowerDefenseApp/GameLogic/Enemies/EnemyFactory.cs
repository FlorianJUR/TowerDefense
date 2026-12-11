using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using TowerDefenseApp.Models;

namespace TowerDefenseApp.GameLogic.Enemies;

public class EnemyFactory
{
    private Dictionary<string, EnemyDefinition> definitions = new Dictionary<string, EnemyDefinition>();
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

        return new Enemy(path, definitions[type]);
    }
}