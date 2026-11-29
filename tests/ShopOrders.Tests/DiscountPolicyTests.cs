using System;
using ShopOrders.Domain;
using Xunit;

namespace ShopOrders.Tests;

public class DiscountPolicyTests
{
    [Fact]
    public void DiscountFor_NegativeAmount_ThrowsOutOfRange()
    {
        // Arrange
        var policy = new DiscountPolicy();

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => policy.DiscountFor(-0.01m, true));
    }

    [Fact]
    public void DiscountFor_ZeroAmountNewCustomer_ReturnsZero()
    {
        // Arrange
        var policy = new DiscountPolicy();

        // Act
        decimal actual = policy.DiscountFor(0m, false);

        // Assert
        Assert.Equal(0.00m, actual);
    }

    [Fact]
    public void DiscountFor_RegularSmallOrder_ReturnsRegularDiscount()
    {
        // Arrange
        var policy = new DiscountPolicy();

        // Act
        decimal actual = policy.DiscountFor(400m, true);

        // Assert
        Assert.Equal(20.00m, actual);
    }

    [Fact]
    public void DiscountFor_BoundaryBelow1000NewCustomer_ReturnsZero()
    {
        // Arrange
        var policy = new DiscountPolicy();

        // Act
        decimal actual = policy.DiscountFor(999.99m, false);

        // Assert
        Assert.Equal(0.00m, actual);
    }

    [Fact]
    public void DiscountFor_BoundaryAt1000NewCustomer_ReturnsBigOrderDiscount()
    {
        // Arrange
        var policy = new DiscountPolicy();

        // Act
        decimal actual = policy.DiscountFor(1000m, false);

        // Assert
        Assert.Equal(100.00m, actual);
    }

    [Fact]
    public void DiscountFor_BoundaryAt1000RegularCustomer_ReturnsCombinedDiscount()
    {
        // Arrange
        var policy = new DiscountPolicy();

        // Act
        decimal actual = policy.DiscountFor(1000m, true);

        // Assert
        Assert.Equal(150.00m, actual);
    }
}
