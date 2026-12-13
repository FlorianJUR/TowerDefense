using TowerDefenseApp.Models;

namespace TowerDefenseApp.GameLogic.Enemies.Movement;

public class FlyingMovement : MovementStrat
{
    public void Move(Enemy enemy, double deltaTime)
    {
        Tile baseTile = enemy.Path[enemy.Path.Count - 1];

        double dx = baseTile.Column - enemy.X;
        double dy = baseTile.Row - enemy.Y;
        double distance = System.Math.Sqrt(dx * dx + dy * dy);
        double step = enemy.Speed * deltaTime;

        if (step >= distance)
        {
            enemy.X = baseTile.Column;
            enemy.Y = baseTile.Row;
            enemy.ReachedBase = true;
        }
        else
        {
            enemy.X = enemy.X + dx / distance * step;
            enemy.Y = enemy.Y + dy / distance * step;
        }
    }
}