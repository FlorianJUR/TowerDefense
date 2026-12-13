using TowerDefenseApp.Models;

namespace TowerDefenseApp.GameLogic.Enemies.Movement;

public class PathMovement : MovementStrat
{
    public void Move(Enemy enemy, double deltaTime)
    {
        Tile target = enemy.Path[enemy.TargetIndex];
        double step = enemy.Speed * deltaTime;

        if (enemy.X < target.Column) enemy.X = enemy.X + step;
        else if (enemy.X > target.Column) enemy.X = enemy.X - step;
        else if (enemy.Y < target.Row) enemy.Y = enemy.Y + step;
        else if (enemy.Y > target.Row) enemy.Y = enemy.Y - step;

        if (enemy.X >= target.Column - step && enemy.X <= target.Column + step
            && enemy.Y >= target.Row - step && enemy.Y <= target.Row + step)
        {
            enemy.X = target.Column;
            enemy.Y = target.Row;
            enemy.TargetIndex++;

            if (enemy.TargetIndex >= enemy.Path.Count)
            {
                enemy.ReachedBase = true;
            }
        }
    }
}