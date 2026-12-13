namespace TowerDefenseApp.GameLogic.Enemies.Movement;

public interface MovementStrat
{
    void Move(Enemy enemy, double deltaTime);
}