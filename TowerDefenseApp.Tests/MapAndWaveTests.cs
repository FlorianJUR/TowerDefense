using System.Collections.Generic;
using TowerDefenseApp.GameLogic.Maps;
using TowerDefenseApp.GameLogic.Waves;
using TowerDefenseApp.Models;

namespace TowerDefenseApp.Tests;

public class MapAndWaveTests
{
    [Fact]
    public void GetTile_Returns_The_Tile_Or_Null_Outside_The_Map()
    {
        GameMap map = Helpers.BuildMap("S.X", "BBB");

        Assert.Equal(TileType.Buildable, map.GetTile(1, 2).Type);
        Assert.Null(map.GetTile(-1, 0));
        Assert.Null(map.GetTile(5, 5));
    }

    [Fact]
    public void GetPath_Follows_The_Winding_Road_From_Spawn_To_Base()
    {
        // S . . .
        // B B B .
        // X . . .
        List<Tile> path = Helpers.BuildMap("S...", "BBB.", "X...").GetPath();

        Assert.Equal(9, path.Count);
        Assert.Equal(TileType.Spawn, path[0].Type);
        Assert.Equal(TileType.Base, path[8].Type);

        // two following tiles always touch each other
        for (int i = 1; i < path.Count; i++)
        {
            int distance = System.Math.Abs(path[i].Row - path[i - 1].Row)
                         + System.Math.Abs(path[i].Column - path[i - 1].Column);
            Assert.Equal(1, distance);
        }
    }

    [Fact]
    public void Wave_Sends_Enemies_One_By_One_After_Their_Delay()
    {
        Wave wave = new Wave(Helpers.MakeWaves(4, ("normal", 2, 1.0)));

        Assert.Null(wave.Update(0.5));
        Assert.Equal("normal", wave.Update(0.5));
        Assert.False(wave.AllSpawned);

        Assert.Equal("normal", wave.Update(1.0));
        Assert.True(wave.AllSpawned);
        Assert.Null(wave.Update(1.0));
    }

    [Fact]
    public void Wave_Waits_The_Pause_Between_Two_Waves_And_Changes_The_Wave_Number()
    {
        Wave wave = new Wave(Helpers.MakeWaves(4, ("a", 1, 1.0), ("b", 1, 1.0)));

        Assert.Equal("a", wave.Update(1.0));
        Assert.Equal(1, wave.WaveNumber);

        Assert.Null(wave.Update(3.5));              // pause of 4 s
        Assert.Equal("b", wave.Update(0.5));
        Assert.Equal(2, wave.WaveNumber);
    }
}
