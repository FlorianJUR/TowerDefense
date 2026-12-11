using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using TowerDefenseApp.GameLogic.Towers.Attacks;

namespace TowerDefenseApp.GameLogic.Towers;

public class TowerFactory
{
    private Dictionary<string, TowerDefinition> definitions = new Dictionary<string, TowerDefinition>();


    private Dictionary<string, AttackStrat> attacks = new Dictionary<string, AttackStrat>()
    {
        { "single", new SingleAttack() },
        { "area", new AreaAttack() },
        { "slow", new SlowAttack() }
    };

    // list of the tower types, in the file order
    public List<string> Types = new List<string>();

    public TowerFactory(string filepath)
    {
        string json = File.ReadAllText(filepath);
        TowerData data = JsonSerializer.Deserialize<TowerData>(json);

        if (data == null)
        {
            throw new System.Exception("Towers impossible to read at: " + filepath);
        }

        foreach (TowerDefinition definition in data.towers)
        {
            definitions[definition.type] = definition;
            Types.Add(definition.type);
        }
    }

    public int GetCost(string type)
    {
        return definitions[type].cost;
    }

    public Tower Create(string type, int row, int column)
    {
        if (definitions.ContainsKey(type) == false)
        {
            throw new System.Exception("Unknown tower type: " + type);
        }

        TowerDefinition definition = definitions[type];
        return new Tower(row, column, definition, attacks[definition.attack]);
    }
}