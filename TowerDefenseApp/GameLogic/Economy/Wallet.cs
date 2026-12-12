namespace TowerDefenseApp.GameLogic.Economy;

public class Wallet
{
    // current gold
    public int Gold = 100;
    public int TotalSpent;

    public bool CanAfford(int price)
    {
        return Gold >= price;
    }

    public void Spend(int price)
    {
        Gold = Gold - price;
        TotalSpent = TotalSpent + price;
    }
    
    public void Earn(int amount)
    {
        Gold = Gold + amount;
    }
}