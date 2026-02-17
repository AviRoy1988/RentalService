using Microsoft.Extensions.Options;
using RentalApp.API.Models;
using RentalApp.API.Models.DTO;
using RentalApp.API.Pricing;
using Xunit;

namespace RentalApp.Tests;

public class SmallCarPricingCalculatorTests
{
    private readonly SmallCarPricingCalculator _calculator;
    private readonly PriceConfig _priceConfig;

    public SmallCarPricingCalculatorTests()
    {
        _priceConfig = new PriceConfig
        {
            BaseDayRental = 100m,
            BaseKmPrice = 5m
        };

        var options = Options.Create(_priceConfig);
        _calculator = new SmallCarPricingCalculator(options);
    }

    [Fact]
    public void Category_ShouldBe_SmallCar()
    {
        // Assert
        Assert.Equal(CarCategory.SmallCar, _calculator.Category);
    }

    [Fact]
    public void CalculatePrice_OneDayRental_ReturnsBaseDayRental()
    {
        // Arrange
        var rental = new RentalDto
        {
            PickupDate = new DateTime(2026, 2, 17),
            ReturnDate = new DateTime(2026, 2, 18),
            PickupMeterReading = 1000,
            ReturnMeterReading = 1100,
            Category = CarCategory.SmallCar
        };

        // Act
        var price = _calculator.CalculatePrice(rental);

        // Assert
        Assert.Equal(100m, price);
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
            Category = CarCategory.SmallCar
        };

        // Act
        var price = _calculator.CalculatePrice(rental);

        // Assert
        Assert.Equal(300m, price); // 3 days * 100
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
            Category = CarCategory.SmallCar
        };

        // Act
        var price = _calculator.CalculatePrice(rental);

        // Assert
        Assert.Equal(200m, price); // Partial day should round up to 2 days
    }

    [Fact]
    public void CalculatePrice_ZeroDays_ReturnsMinimumPrice()
    {
        // Arrange
        var rental = new RentalDto
        {
            PickupDate = new DateTime(2026, 2, 17, 10, 0, 0),
            ReturnDate = new DateTime(2026, 2, 17, 12, 0, 0),
            PickupMeterReading = 1000,
            ReturnMeterReading = 1050,
            Category = CarCategory.SmallCar
        };

        // Act
        var price = _calculator.CalculatePrice(rental);

        // Assert
        Assert.Equal(100m, price); // Should charge at least 1 day
    }
}
