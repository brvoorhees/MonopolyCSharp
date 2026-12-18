using MonopolyCSharp;
using Xunit;

namespace MonopolyCSharp.Tests;

public class PlayerTests
{
    [Theory]
    [InlineData(1, 1500)]
    [InlineData(2, 2500)]
    public void Constructor_SetsStartingMoneyForGameVersion(int version, int expectedMoney)
    {
        var player = new Player(1, version, "Top Hat");

        Assert.Equal(expectedMoney, player.PlayerMoney);
    }
}
