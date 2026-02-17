using Microsoft.Extensions.Options;
using RentalApp.API.Models;
using RentalApp.API.Models.DTO;
using RentalApp.API.Pricing;
using Xunit;

namespace RentalApp.Tests;

public class TruckPriceCalculatorTests
{
    private readonly TruckPriceCalculator _calculator;
    private readonly PriceConfig _priceConfig;

    public TruckPriceCalculatorTests()
    {
        _priceConfig = new PriceConfig
        {
            BaseDayRental = 100m,
            BaseKmPrice = 5m
        };

        var options = Options.Create(_priceConfig);
        _calculator = new TruckPriceCalculator(options);
    }

    [Fact]
    public void Category_ShouldBe_Truck()
    {
        // Assert
        Assert.Equal(CarCategory.Truck, _calculator.Category);
    }

    [Fact]
    public void CalculatePrice_OneDayRental_ReturnsBaseDayRentalWith50PercentPremium()
    {
        // Arrange
        var rental = new RentalDto
        {
            PickupDate = new DateTime(2026, 2, 17),
            ReturnDate = new DateTime(2026, 2, 18),
            PickupMeterReading = 1000,
            ReturnMeterReading = 1100,
            Category = CarCategory.Truck
        };

        // Act
        var price = _calculator.CalculatePrice(rental);

        // Assert
        // (100 * 1 * 1.5) + (5 * 100 * 1.5) = 150 + 750 = 900
        Assert.Equal(900m, price);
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
            Category = CarCategory.Truck
        };

        // Act
        var price = _calculator.CalculatePrice(rental);

        // Assert
        // (100 * 3 * 1.5) + (5 * 300 * 1.5) = 450 + 2250 = 2700
        Assert.Equal(2700m, price);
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
            Category = CarCategory.Truck
        };

        // Act
        var price = _calculator.CalculatePrice(rental);

        // Assert
        // (100 * 2 * 1.5) + (5 * 150 * 1.5) = 300 + 1125 = 1425
        Assert.Equal(1425m, price);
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
            Category = CarCategory.Truck
        };

        // Act
        var price = _calculator.CalculatePrice(rental);

        // Assert
        // (100 * 1 * 1.5) + (5 * 0 * 1.5) = 150
        Assert.Equal(150m, price);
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
            Category = CarCategory.Truck
        };

        // Act
        var price = _calculator.CalculatePrice(rental);

        // Assert
        // (100 * 5 * 1.5) + (5 * 1500 * 1.5) = 750 + 11250 = 12000
        Assert.Equal(12000m, price);
    }

    [Fact]
    public void CalculatePrice_ShortDistance_CalculatesCorrectly()
    {
        // Arrange
        var rental = new RentalDto
        {
            PickupDate = new DateTime(2026, 2, 17),
            ReturnDate = new DateTime(2026, 2, 19),
            PickupMeterReading = 1000,
            ReturnMeterReading = 1050,
            Category = CarCategory.Truck
        };

        // Act
        var price = _calculator.CalculatePrice(rental);

        // Assert
        // (100 * 2 * 1.5) + (5 * 50 * 1.5) = 300 + 375 = 675
        Assert.Equal(675m, price);
    }
}
