using System.Collections.Generic;
using System;
using System.IO;
using TowerDefenseApp.GameLogic.Maps;
using TowerDefenseApp.Models;
using TowerDefenseApp.GameLogic.Engine;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using TowerDefenseApp.GameLogic.Towers;
using System.Collections.ObjectModel;
using TowerDefenseApp.GameLogic.Waves;
using TowerDefenseApp.GameLogic.Enemies;
using TowerDefenseApp.GameLogic.Towers.Targeting;
using TowerDefenseApp.Database;


namespace TowerDefenseApp.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public List<TileViewModel> tilesview { get; set; } = new List<TileViewModel>();

    // add to list form the screen
    public ObservableCollection<TowerViewModel> towersview { get; set; } = new ObservableCollection<TowerViewModel>();
    public ObservableCollection<EnemyViewModel> enemiesview { get; set; } = new ObservableCollection<EnemyViewModel>();

    public GameEngine engine;
    public DispatcherTimer timer = new DispatcherTimer();

    private int selectedRow;
    private int selectedColumn;
    private List<TargetingStrat> strategies = new List<TargetingStrat>()
    {
        new ClosestTargeting(),
        new StrongestTargeting(),
        new WeakestTargeting()
    };

    private string selectedType;
    private TowerFactory towerFactory;

    private IScoreRepository scoreRepository = new JsonScoreRepository();

    [ObservableProperty] private string scoresText = "";

    [ObservableProperty] private bool isTileSelected = false;
    [ObservableProperty] private double selectedX;
    [ObservableProperty] private double selectedY;
    [ObservableProperty] private string messageText = "Click sur une case verte pour construire une tour";

    [ObservableProperty] private string goldText = "Or : 100";
    [ObservableProperty] private string timeText;
    [ObservableProperty] private string healthText;
    [ObservableProperty] private string endGameText = "";
    [ObservableProperty] private string targetingText = "Ciblage: Proche";
    [ObservableProperty] private string towerTypeText = "Tour: basique";
    [ObservableProperty] private bool isGameOver = false;

    public MainViewModel()
    {
        // created once: tower definitions never change between games
        string towersPath = Path.Combine(AppContext.BaseDirectory, "Database", "TowersType", "TowerType.json");
        towerFactory = new TowerFactory(towersPath);
        selectedType = towerFactory.Types[0];

        timer.Interval = TimeSpan.FromMilliseconds(16);
        timer.Tick += OnTick;

        ShowScores();
        StartGame();
    }

    public void StartGame()
    {
        timer.Stop();

        string path = Path.Combine(AppContext.BaseDirectory, "Database", "Maps", "Map1.json");
        GameMap map = new LoadMap().Load(path);

        string wavesPath = Path.Combine(AppContext.BaseDirectory, "Database", "Waves", "Wave.json");
        WaveData waves = new LoadWave().Load(wavesPath);

        string enemiesPath = Path.Combine(AppContext.BaseDirectory, "Database", "EnemiesType", "EnemyType.json");
        EnemyFactory enemyFactory = new EnemyFactory(enemiesPath, map.GetPath());

        engine = new GameEngine(map, waves, enemyFactory, towerFactory);   // towerFactory reused

        tilesview.Clear();
        towersview.Clear();
        enemiesview.Clear();

        foreach (Tile tile in map.tiles)
        {
            tilesview.Add(new TileViewModel(tile));
        }

        IsTileSelected = false;
        EndGameText = "";
        IsGameOver = false;

        timer.Start();
    }

    public void OnTick(object? sender, EventArgs e)
    {
        engine.Update(0.016);
        GoldText = "Or : " + engine.Wallet.Gold;
        TimeText = "Temps : " + engine.time.ToString("F1") + " s, Vague " + engine.Wave.WaveNumber + ", Base : " + engine.gamebase.Health + " PV";

        if (engine.State == GameState.Won) EndGameText = "VICTOIRE";
        if (engine.State == GameState.Lost) EndGameText = "DÉFAITE: Base détruite";
        if (engine.State != GameState.Playing)
        {
            timer.Stop();
            SaveScore();
            IsGameOver = true;
        }

        enemiesview.Clear();

        foreach (Enemy enemy in engine.Enemies)
        {
            enemiesview.Add(new EnemyViewModel(enemy));
        }
    }

    public void SelectTile(TileViewModel tile)
    {
        selectedRow = tile.row;
        selectedColumn = tile.column;

        SelectedX = tile.column * TileViewModel.size;
        SelectedY = tile.row * TileViewModel.size;
        IsTileSelected = true;

        ShowTileInfo();
    }

    private void ShowTileInfo()
    {
        Tower tower = engine.GetTower(selectedRow, selectedColumn);

        if (tower == null)
        {
            TargetingText = "Sélectionne une tour";
        }
        else
        {
            TargetingText = "Niveau: " + tower.Level + ", Ciblage: " + tower.targeting.Name + ", Vente: " + tower.SellPrice();
        }
    }
    public void BuildTower()
    {
        if (IsTileSelected == false)
        {
            MessageText = "Sélectionne une case";
            return;
        }

        if (engine.CanBuild(selectedRow, selectedColumn) == false)
        {
            MessageText = "Terrain inconstructible";
            return;
        }

        if (engine.CanAffordTower(selectedType) == false)
        {
            MessageText = "Pas assez d'or";
            return;
        }
        AddTower();
    }

    private void AddTower()
    {
        Tower tower = engine.BuildTower(selectedType, selectedRow, selectedColumn);
        towersview.Add(new TowerViewModel(tower));
        MessageText = "Tour contruite";
    }

    public void ChangeTargeting()
    {
        if (IsTileSelected == false)
        {
            MessageText = "Sélectionne une case";
            return;
        }

        Tower tower = engine.GetTower(selectedRow, selectedColumn);

        if (tower == null)
        {
            MessageText = "Pas de tour sur cette case";
            return;
        }

        int index = 0;
        for (int i = 0; i < strategies.Count; i++)
        {
            if (strategies[i].Name == tower.targeting.Name) 
            {
                index = i;
            }
        }

        // return to the first strategy
        int next = (index + 1) % strategies.Count;
        tower.targeting = strategies[next];

        ShowTileInfo();
    }

    public void ChangeTowerType()
    {
        int index = towerFactory.Types.IndexOf(selectedType);
        int next = (index + 1) % towerFactory.Types.Count;
        selectedType = towerFactory.Types[next];
        TowerTypeText = "Tour: " + selectedType + " (" + towerFactory.GetCost(selectedType) + " gold)";
    }

    private Tower GetSelectedTower()
    {
        Tower tower = engine.GetTower(selectedRow, selectedColumn);

        if (tower == null)
        {
            MessageText = "Pas de tour sur cette case";
        }

        return tower;
    }

    public void UpgradeSelectedTower()
    {
        Tower tower = GetSelectedTower();
        if (tower == null) return;

        if (tower.CanUpgrade() == false)
        {
            MessageText = "Niveau Max";
            return;
        }

        if (engine.CanAffordUpgrade(tower) == false)
        {
            MessageText = "Pas assez d'or";
            return;
        }

        engine.UpgradeTower(tower);
        RefreshTowerViews();
        MessageText = "Tour améliorée: niveau " + tower.Level;
    }

    public void SellSelectedTower()
    {
        Tower tower = GetSelectedTower();
        if (tower == null) return;

        engine.SellTower(tower);
        RefreshTowerViews();
        ShowTileInfo();
        MessageText = "Tour vendue";
    }

    private void RefreshTowerViews()
    {
        towersview.Clear();
        foreach (Tower tower in engine.Towers)
        {
            towersview.Add(new TowerViewModel(tower));
        }
    }

    private void SaveScore()
    {
        ScoreEntry entryScore = new ScoreEntry();
        entryScore.Wave = engine.Wave.WaveNumber;
        entryScore.GoldSpent = engine.Wallet.TotalSpent;
        entryScore.Date = DateTime.Now.ToString("yyyy-MM-dd HH:mm");

        if (engine.State == GameState.Won) entryScore.Result = "Victoire";
        else entryScore.Result = "Défaite";

        scoreRepository.Add(entryScore);
        ShowScores();
    }

    private void ShowScores()
    {
        List<ScoreEntry> scores = scoreRepository.Load();
        string text = "Meilleurs scores:\n";

        for (int i = 0; i < scores.Count; i++)
        {
            ScoreEntry s = scores[i];
            text = text + (i + 1) + ". Vague " + s.Wave + ", " + s.Result
                + ", " + s.GoldSpent + " or, " + s.Date + "\n";
        }
        ScoresText = text;
    }

}
