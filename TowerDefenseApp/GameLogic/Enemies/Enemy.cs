using System.Collections.Generic;
using TowerDefenseApp.Models;

namespace TowerDefenseApp.GameLogic.Enemies;

public class Enemy
{
    public int GoldReward = 20;
    
    // in tile position
    public double X;
    public double Y;
    public double Speed = 3;
    public int Health = 5;

    public bool ReachedBase = false;
    public bool EnemyDead = false;
    private List<Tile> path;
    private int targetIndex = 1;

    // constructor: get on the spawn tile
    public Enemy(List<Tile> path, int health)
    {
        this.path = path;
        Health = health;
        X = path[0].Column;
        Y = path[0].Row;
    }

    public void Update(double deltaTime)
    {
        if (ReachedBase) return;

        Tile target = path[targetIndex];
        double step = Speed * deltaTime;

        // actual move
        if (X < target.Column) X = X + step; 
        else if (X > target.Column) X = X - step;
        else if (Y < target.Row) Y = Y + step;
        else if (Y > target.Row) Y = Y - step;

        if (X >= target.Column - step && X <= target.Column + step
            && Y >= target.Row - step && Y <= target.Row + step)
        {
            X = target.Column;
            Y = target.Row;
            targetIndex++;

            if (targetIndex >= path.Count)
            {
                ReachedBase = true;
            }
        }
    }

    public void TakeDamage(int damage)
    {
        Health = Health - damage;

        if (Health <= 0)
        {
            Health = 0;
            EnemyDead = true;
        }
    }

    // bigger = closer to the base, must be one enemy /tile
    public double MapProgress()
    {
        return targetIndex;
    }
}