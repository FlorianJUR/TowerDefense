using CommunityToolkit.Mvvm.ComponentModel;
using TowerDefenseApp.GameLogic.Enemies;

namespace TowerDefenseApp.ViewModels;

public partial class EnemyViewModel : ObservableObject
{
    private Enemy enemy;

    [ObservableProperty] private double posX;
    [ObservableProperty] private double posY;

    public double size { get; set; } = 20;

    public EnemyViewModel(Enemy enemy)
    {
        this.enemy = enemy;
        Refresh();
    }

    // converts the position from tiles to pixels
    public void Refresh()
    {
        double offset = (TileViewModel.size - size) / 2;
        PosX = enemy.X * TileViewModel.size + offset;
        PosY = enemy.Y * TileViewModel.size + offset;
    }

    public Enemy GetEnemy()
    {
        return enemy;
    }
}