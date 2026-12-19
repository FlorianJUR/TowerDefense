using TowerDefenseApp.GameLogic.Base;
using TowerDefenseApp.GameLogic.Economy;

namespace TowerDefenseApp.Tests;

public class EconomyAndBaseTests
{
    [Fact]
    public void Wallet_Spend_And_Earn_Update_The_Gold_And_The_Total_Spent()
    {
        Wallet wallet = new Wallet();            // starts with 100 gold
        Assert.True(wallet.CanAfford(100));
        Assert.False(wallet.CanAfford(101));

        wallet.Spend(40);
        wallet.Earn(25);

        Assert.Equal(85, wallet.Gold);
        Assert.Equal(40, wallet.TotalSpent);
    }

    [Fact]
    public void GameBase_Is_Destroyed_When_Its_Health_Reaches_Zero()
    {
        GameBase gameBase = new GameBase();      // starts with 100 health

        gameBase.TakeDamage(60);
        Assert.False(gameBase.IsDestroyed);

        gameBase.TakeDamage(60);
        Assert.True(gameBase.IsDestroyed);
    }
}
