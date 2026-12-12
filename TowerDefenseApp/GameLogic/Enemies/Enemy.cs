using System.Collections.Generic;
using TowerDefenseApp.Models;

namespace TowerDefenseApp.GameLogic.Enemies;

public class Enemy
{
   
    // in tile position
    public double X;
    public double Y;
    public double Speed;
    public int GoldReward;
    public double Health;
    public string Type;
    public double Damage;
    public string Color;
    public double Size;
    public bool ImmuneToSlow;
    public double MaxHealth;
    public bool ReachedBase = false;
    public bool EnemyDead = false;
    private List<Tile> path;
    private int targetIndex = 1;

    private double baseSpeed;
    private double slowTimer = 0;

    public Enemy(List<Tile> path, EnemyDefinition definition)
    {
        this.path = path;

        Type = definition.type;
        Health = definition.health;
        Speed = definition.speed;
        GoldReward = definition.reward;
        Damage = definition.damage;
        Color = definition.color;
        Size = definition.size;
        ImmuneToSlow = definition.immuneToSlow;

        baseSpeed = Speed;
        MaxHealth = Health;

        X = path[0].Column;
        Y = path[0].Row;
    }

    public void Update(double deltaTime)
    {
        if (ReachedBase) return;

        Tile target = path[targetIndex];
        double step = Speed * deltaTime;

        if (slowTimer > 0)
        {
            slowTimer = slowTimer - deltaTime;
            if (slowTimer <= 0) Speed = baseSpeed;
        }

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

    public void TakeDamage(double damage)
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

    public void Slow(double factor, double duration)
    {
        if (ImmuneToSlow) return;
        Speed = baseSpeed * factor;
        slowTimer = duration;
    }

}