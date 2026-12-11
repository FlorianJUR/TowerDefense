using CommunityToolkit.Mvvm.ComponentModel;
using TowerDefenseApp.GameLogic.Enemies;

namespace TowerDefenseApp.ViewModels;

public partial class EnemyViewModel : ObservableObject
{
    private Enemy enemy;

    [ObservableProperty] private double posX;
    [ObservableProperty] private double posY;

    public string color { get; set; }
    public double size { get; set; }

    public EnemyViewModel(Enemy enemy)
    {
        this.enemy = enemy;
        color = enemy.Color;
        size = enemy.Size;
        Refresh();
    }

    // converts the position from tiles to pixels
    public void Refresh()
    {
        double offset = (TileViewModel.size - size) / 2;
        PosX = enemy.X * TileViewModel.size + offset;
        PosY = enemy.Y * TileViewModel.size + offset;
    }

}