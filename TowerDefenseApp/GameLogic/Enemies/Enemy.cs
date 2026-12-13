using System.Collections.Generic;
using TowerDefenseApp.GameLogic.Enemies.Movement;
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
    public List<Tile> Path;
    public int TargetIndex = 1;

    private double baseSpeed;
    private double slowTimer = 0;
    private MovementStrat movement;

    public Enemy(List<Tile> path, EnemyDefinition definition, MovementStrat movement)
    {
        this.Path = path;
        this.movement = movement;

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

        if (slowTimer > 0)
        {
            slowTimer = slowTimer - deltaTime;
            if (slowTimer <= 0) Speed = baseSpeed;
        }

        movement.Move(this, deltaTime);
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

    public double MapProgress()
    {
        double dx = X - Path[0].Column;
        double dy = Y - Path[0].Row;
        return System.Math.Sqrt(dx * dx + dy * dy);
    }

    public void Slow(double factor, double duration)
    {
        if (ImmuneToSlow) return;
        Speed = baseSpeed * factor;
        slowTimer = duration;
    }

}