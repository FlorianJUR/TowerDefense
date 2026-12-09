namespace TowerDefenseApp.GameLogic.Waves;

public class Wave
{
    private WaveData data;

    private int CurrentWave = 0;
    private int SpawnedInWave = 0;   //enemies already spawned in this wave
    private double timer = 0;        //since the last spawn

    public bool AllSpawned = false;

    //constructor
    public Wave(WaveData data)
    {
        this.data = data;
        timer = 0;
    }

    public int WaveNumber
    {
        get { return CurrentWave + 1; }
    }

    // returns the health of an enemy to be spawn (0 if none to be spawn)
    public int Update(double deltaTime)
    {
        if (AllSpawned) return 0;

        WaveInfo wave = data.waves[CurrentWave];
        timer = timer + deltaTime;

        if (timer < wave.delay) return 0;

        // spawn an ennemy ands restart the timer
        timer = 0;
        SpawnedInWave = SpawnedInWave + 1;
        int health = wave.health;

        if (SpawnedInWave >= wave.count)
        {
            SpawnedInWave = 0;
            CurrentWave = CurrentWave + 1;

            if (CurrentWave >= data.waves.Count)
            {
                AllSpawned = true;
            }
        }

        return health;
    }
}