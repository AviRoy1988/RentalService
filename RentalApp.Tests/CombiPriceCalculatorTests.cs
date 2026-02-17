using Microsoft.Extensions.Options;
using RentalApp.API.Models;
using RentalApp.API.Models.DTO;
using RentalApp.API.Pricing;
using Xunit;

namespace RentalApp.Tests;

public class CombiPriceCalculatorTests
{
    private readonly CombiPriceCalculator _calculator;
    private readonly PriceConfig _priceConfig;

    public CombiPriceCalculatorTests()
    {
        _priceConfig = new PriceConfig
        {
            BaseDayRental = 100m,
            BaseKmPrice = 5m
        };

        var options = Options.Create(_priceConfig);
        _calculator = new CombiPriceCalculator(options);
    }

    [Fact]
    public void Category_ShouldBe_Combi()
    {
        // Assert
        Assert.Equal(CarCategory.Combi, _calculator.Category);
    }

    [Fact]
    public void CalculatePrice_OneDayRental_ReturnsBaseDayRentalWith30PercentPremium()
    {
        // Arrange
        var rental = new RentalDto
        {
            PickupDate = new DateTime(2026, 2, 17),
            ReturnDate = new DateTime(2026, 2, 18),
            PickupMeterReading = 1000,
            ReturnMeterReading = 1100,
            Category = CarCategory.Combi
        };

        // Act
        var price = _calculator.CalculatePrice(rental);

        // Assert
        // (100 * 1 * 1.3) + (5 * 100) = 130 + 500 = 630
        Assert.Equal(630m, price);
    }

    [Fact]
    public void CalculatePrice_ThreeDayRental_ReturnsCorrectPrice()
    {
        // Arrange
        var rental = new RentalDto
        {
            PickupDate = new DateTime(2026, 2, 17),
            ReturnDate = new DateTime(2026, 2, 20),
            PickupMeterReading = 1000,
            ReturnMeterReading = 1300,
            Category = CarCategory.Combi
        };

        // Act
        var price = _calculator.CalculatePrice(rental);

        // Assert
        // (100 * 3 * 1.3) + (5 * 300) = 390 + 1500 = 1890
        Assert.Equal(1890m, price);
    }

    [Fact]
    public void CalculatePrice_PartialDay_RoundsUpToFullDay()
    {
        // Arrange
        var rental = new RentalDto
        {
            PickupDate = new DateTime(2026, 2, 17, 10, 0, 0),
            ReturnDate = new DateTime(2026, 2, 18, 15, 0, 0),
            PickupMeterReading = 1000,
            ReturnMeterReading = 1150,
            Category = CarCategory.Combi
        };

        // Act
        var price = _calculator.CalculatePrice(rental);

        // Assert
        // (100 * 2 * 1.3) + (5 * 150) = 260 + 750 = 1010
        Assert.Equal(1010m, price);
    }

    [Fact]
    public void CalculatePrice_ZeroKilometers_OnlyChargeDayRental()
    {
        // Arrange
        var rental = new RentalDto
        {
            PickupDate = new DateTime(2026, 2, 17),
            ReturnDate = new DateTime(2026, 2, 18),
            PickupMeterReading = 1000,
            ReturnMeterReading = 1000,
            Category = CarCategory.Combi
        };

        // Act
        var price = _calculator.CalculatePrice(rental);

        // Assert
        // (100 * 1 * 1.3) + (5 * 0) = 130
        Assert.Equal(130m, price);
    }

    [Fact]
    public void CalculatePrice_HighMileage_CalculatesCorrectly()
    {
        // Arrange
        var rental = new RentalDto
        {
            PickupDate = new DateTime(2026, 2, 17),
            ReturnDate = new DateTime(2026, 2, 22),
            PickupMeterReading = 1000,
            ReturnMeterReading = 2500,
            Category = CarCategory.Combi
        };

        // Act
        var price = _calculator.CalculatePrice(rental);

        // Assert
        // (100 * 5 * 1.3) + (5 * 1500) = 650 + 7500 = 8150
        Assert.Equal(8150m, price);
    }
}
