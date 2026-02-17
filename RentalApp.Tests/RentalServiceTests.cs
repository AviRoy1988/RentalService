using Microsoft.Extensions.Logging;
using Moq;
using RentalApp.API.Models;
using RentalApp.API.Models.DTO;
using RentalApp.API.Pricing;
using RentalApp.API.Repositories;
using RentalApp.API.Services;
using Xunit;

namespace RentalApp.Tests;

public class RentalServiceTests
{
    private readonly Mock<IRentalRepository> _mockRepository;
    private readonly Mock<IPriceCalculator> _mockPriceCalculator;
    private readonly Mock<ILogger<RentalService>> _mockLogger;
    private readonly RentalService _service;

    public RentalServiceTests()
    {
        _mockRepository = new Mock<IRentalRepository>();
        _mockPriceCalculator = new Mock<IPriceCalculator>();
        _mockLogger = new Mock<ILogger<RentalService>>();
        _mockPriceCalculator.Setup(c => c.Category).Returns(CarCategory.SmallCar);

        var calculators = new List<IPriceCalculator> { _mockPriceCalculator.Object };
        var priceCalculatorSelector = new PriceCalculatorSelector(calculators);
        _service = new RentalService(_mockRepository.Object, priceCalculatorSelector, _mockLogger.Object);
    }

    [Fact]
    public async Task RegisterPickupAsync_ValidRequest_ReturnsRentalDto()
    {
        // Arrange
        var request = new CarPickupRegisterRequest
        {
            RegistrationNumber = "ABC123",
            SocialSecurityNumber = "1234567890",
            Category = CarCategory.SmallCar,
            PickupDate = new DateTime(2026, 2, 17),
            PickupMeterReading = 1000
        };

        var expectedRental = new Rental
        {
            Id = 1,
            BookingNumber = Guid.NewGuid(),
            RegistrationNumber = request.RegistrationNumber,
            SocialSecurityNumber = request.SocialSecurityNumber,
            Category = request.Category,
            PickupDate = request.PickupDate,
            PickupMeterReading = request.PickupMeterReading
        };

        _mockRepository
            .Setup(r => r.AddAsync(It.IsAny<Rental>()))
            .ReturnsAsync(expectedRental);

        // Act
        var result = await _service.RegisterPickupAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedRental.BookingNumber, result.BookingNumber);
        Assert.Equal(request.RegistrationNumber, result.RegistrationNumber);
        Assert.Equal(request.SocialSecurityNumber, result.SocialSecurityNumber);
        Assert.Equal(request.Category, result.Category);
        Assert.Equal(request.PickupDate, result.PickupDate);
        Assert.Equal(request.PickupMeterReading, result.PickupMeterReading);

        _mockRepository.Verify(r => r.AddAsync(It.IsAny<Rental>()), Times.Once);
    }

    [Fact]
    public async Task GetRentalByBookingNumberAsync_ValidBookingNumber_ReturnsRentalDto()
    {
        // Arrange
        var bookingNumber = Guid.NewGuid();
        var rental = new Rental
        {
            Id = 1,
            BookingNumber = bookingNumber,
            RegistrationNumber = "ABC123",
            SocialSecurityNumber = "1234567890",
            Category = CarCategory.SmallCar,
            PickupDate = new DateTime(2026, 2, 17),
            PickupMeterReading = 1000
        };

        _mockRepository
            .Setup(r => r.GetRentalByBookingNumberAsync(bookingNumber))
            .ReturnsAsync(rental);

        // Act
        var result = await _service.GetRentalByBookingNumberAsync(bookingNumber.ToString());

        // Assert
        Assert.NotNull(result);
        Assert.Equal(rental.BookingNumber, result.BookingNumber);
        Assert.Equal(rental.RegistrationNumber, result.RegistrationNumber);
    }

    [Fact]
    public async Task GetRentalByBookingNumberAsync_InvalidFormat_ThrowsArgumentException()
    {
        // Arrange
        var invalidBookingNumber = "invalid-guid";

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            async () => await _service.GetRentalByBookingNumberAsync(invalidBookingNumber));
    }

    [Fact]
    public async Task GetRentalByBookingNumberAsync_NotFound_ReturnsNull()
    {
        // Arrange
        var bookingNumber = Guid.NewGuid();
        
        _mockRepository
            .Setup(r => r.GetRentalByBookingNumberAsync(bookingNumber))
            .ReturnsAsync((Rental?)null);

        // Act
        var result = await _service.GetRentalByBookingNumberAsync(bookingNumber.ToString());

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task RegisterReturnAsync_ValidRequest_UpdatesRentalAndCalculatesPrice()
    {
        // Arrange
        var bookingNumber = Guid.NewGuid();
        var rental = new Rental
        {
            Id = 1,
            BookingNumber = bookingNumber,
            RegistrationNumber = "ABC123",
            SocialSecurityNumber = "1234567890",
            Category = CarCategory.SmallCar,
            PickupDate = new DateTime(2026, 2, 17),
            PickupMeterReading = 1000
        };

        var returnRequest = new CarReturnRegisterRequest
        {
            ReturnDate = new DateTime(2026, 2, 20),
            ReturnMeterReading = 1300
        };

        _mockRepository
            .Setup(r => r.GetRentalByBookingNumberAsync(bookingNumber))
            .ReturnsAsync(rental);

        _mockPriceCalculator
            .Setup(c => c.CalculatePrice(It.IsAny<RentalDto>()))
            .Returns(300m);

        _mockRepository
            .Setup(r => r.UpdateAsync(It.IsAny<Rental>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _service.RegisterReturnAsync(bookingNumber.ToString(), returnRequest);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(returnRequest.ReturnDate, result.ReturnDate);
        Assert.Equal(returnRequest.ReturnMeterReading, result.ReturnMeterReading);
        Assert.Equal(300m, result.TotalPrice);

        _mockRepository.Verify(r => r.UpdateAsync(It.IsAny<Rental>()), Times.Once);
    }

    [Fact]
    public async Task RegisterReturnAsync_ReturnDateBeforePickupDate_ThrowsArgumentException()
    {
        // Arrange
        var bookingNumber = Guid.NewGuid();
        var rental = new Rental
        {
            Id = 1,
            BookingNumber = bookingNumber,
            RegistrationNumber = "ABC123",
            SocialSecurityNumber = "1234567890",
            Category = CarCategory.SmallCar,
            PickupDate = new DateTime(2026, 2, 17),
            PickupMeterReading = 1000
        };

        var returnRequest = new CarReturnRegisterRequest
        {
            ReturnDate = new DateTime(2026, 2, 15), // Before pickup date
            ReturnMeterReading = 1300
        };

        _mockRepository
            .Setup(r => r.GetRentalByBookingNumberAsync(bookingNumber))
            .ReturnsAsync(rental);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            async () => await _service.RegisterReturnAsync(bookingNumber.ToString(), returnRequest));

        Assert.Contains("Return date cannot be earlier than pickup date", exception.Message);
    }

    [Fact]
    public async Task RegisterReturnAsync_ReturnMeterReadingLessThanPickup_ThrowsArgumentException()
    {
        // Arrange
        var bookingNumber = Guid.NewGuid();
        var rental = new Rental
        {
            Id = 1,
            BookingNumber = bookingNumber,
            RegistrationNumber = "ABC123",
            SocialSecurityNumber = "1234567890",
            Category = CarCategory.SmallCar,
            PickupDate = new DateTime(2026, 2, 17),
            PickupMeterReading = 1000
        };

        var returnRequest = new CarReturnRegisterRequest
        {
            ReturnDate = new DateTime(2026, 2, 20),
            ReturnMeterReading = 900 // Less than pickup reading
        };

        _mockRepository
            .Setup(r => r.GetRentalByBookingNumberAsync(bookingNumber))
            .ReturnsAsync(rental);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            async () => await _service.RegisterReturnAsync(bookingNumber.ToString(), returnRequest));

        Assert.Contains("Return meter reading cannot be less than pickup meter reading", exception.Message);
    }

    [Fact]
    public async Task RegisterReturnAsync_RentalNotFound_ThrowsKeyNotFoundException()
    {
        // Arrange
        var bookingNumber = Guid.NewGuid();
        var returnRequest = new CarReturnRegisterRequest
        {
            ReturnDate = new DateTime(2026, 2, 20),
            ReturnMeterReading = 1300
        };

        _mockRepository
            .Setup(r => r.GetRentalByBookingNumberAsync(bookingNumber))
            .ReturnsAsync((Rental?)null);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(
            async () => await _service.RegisterReturnAsync(bookingNumber.ToString(), returnRequest));
    }
}
