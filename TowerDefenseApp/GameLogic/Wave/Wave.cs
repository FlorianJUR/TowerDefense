using System.Collections.Generic;

namespace TowerDefenseApp.GameLogic.Waves;

public class SpawnStep
{
    public string Type;
    public double WaitBefore;
    public int Wave;
}

public class Wave
{
    // the list of all enemies to send, in order
    private List<SpawnStep> steps = new List<SpawnStep>();

    private int nextStep = 0;
    private double timer = 0;

    public bool AllSpawned = false;
    public int WaveNumber = 1;  // wave number on screen

    public Wave(WaveData data)
    {
        for (int w = 0; w < data.waves.Count; w++)
        {
            bool firstEnemyOfWave = true;

            foreach (GroupInfo group in data.waves[w].enemies)
            {

                for (int i = 0; i < group.count; i++)
                {
                    SpawnStep step = new SpawnStep();
                    step.Type = group.type;
                    step.Wave = w + 1;
                    step.WaitBefore = group.delay;

                    if (firstEnemyOfWave == true && w > 0)
                    {
                        step.WaitBefore = data.waveDelay;
                    }

                    firstEnemyOfWave = false;
                    steps.Add(step);
                }
            }
        }
        if (steps.Count == 0)
        {
            AllSpawned = true;
        }
    }

    public string Update(double deltaTime)
    {
        if (AllSpawned == true) return null;

        timer = timer + deltaTime;

        SpawnStep step = steps[nextStep];

        if (timer < step.WaitBefore) return null;

        timer = 0;
        WaveNumber = step.Wave;
        nextStep = nextStep + 1;

        if (nextStep >= steps.Count)
        {
            AllSpawned = true;
        }

        return step.Type;
    }
}