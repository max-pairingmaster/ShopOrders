using Xunit;

namespace ShopOrders.Tests;

public class CiDemoFailureTest
{
    [Fact]
    public void Test_IntentionalFailure_ForCiPipelineDemonstration()
    {
        Assert.True(false, "Навмисне падіння тесту для демонстрації зупинки конвеєра CI в гілці ci-demo");
    }
}
