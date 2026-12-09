using System.IO;
using System.Text.Json;

namespace TowerDefenseApp.GameLogic.Waves;

public class LoadWave
{
    public WaveData Load(string wavefilepath)
    {
        string jsonfile = File.ReadAllText(wavefilepath);
        WaveData? filedata = JsonSerializer.Deserialize<WaveData>(jsonfile);

        if (filedata == null)
        {
            throw new System.Exception("Waves impossible to read at: " + wavefilepath);
        }

        return filedata;
    }
}