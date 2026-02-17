using RentalApp.API.Models;
using RentalApp.API.Models.DTO;
using RentalApp.API.Pricing;
using RentalApp.API.Repositories;

namespace RentalApp.API.Services;

public class RentalService: IRentalService
{
    private readonly IRentalRepository _rentalRepository;
    private readonly PriceCalculatorSelector _priceCalculatorSelector;
    private readonly ILogger<RentalService> _logger;

    public RentalService(IRentalRepository rentalRepository, PriceCalculatorSelector priceCalculatorSelector, ILogger<RentalService> logger)
    {
        _rentalRepository = rentalRepository;
        _priceCalculatorSelector = priceCalculatorSelector;
        _logger = logger;
    }

    public Task DeleteRentalAsync(Guid bookingNumber)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<RentalDto>> GetAllRentalsAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<RentalDto?> GetRentalByBookingNumberAsync(string bookingNumber)
    {
        if(!Guid.TryParse(bookingNumber, out var bookingGuid))
        {
            throw new ArgumentException("Invalid booking number format", nameof(bookingNumber));
        }

        var rental = await _rentalRepository.GetRentalByBookingNumberAsync(bookingGuid);

        return rental == null ? null : new RentalDto
        {
            BookingNumber = rental.BookingNumber,
            RegistrationNumber = rental.RegistrationNumber,
            SocialSecurityNumber = rental.SocialSecurityNumber,
            Category = rental.Category,
            PickupDate = rental.PickupDate,
            PickupMeterReading = rental.PickupMeterReading,
            ReturnDate = rental.ReturnDate,
            ReturnMeterReading = rental.ReturnMeterReading,
            TotalPrice = rental.TotalPrice
        };
    }

    public async Task<RentalDto> RegisterPickupAsync(CarPickupRegisterRequest request)
    {
        _logger.LogInformation("Registering pickup for car {RegistrationNumber} in category {Category}", request.RegistrationNumber, request.Category);
        var rental = new Rental
        {
            BookingNumber = Guid.NewGuid(),
            SocialSecurityNumber = request.SocialSecurityNumber,
            Category = request.Category,
            PickupDate = request.PickupDate,
            PickupMeterReading = request.PickupMeterReading,
            RegistrationNumber = request.RegistrationNumber
        };

        var createdRental = await _rentalRepository.AddAsync(rental);

        return new RentalDto
        {
            BookingNumber = createdRental.BookingNumber,
            SocialSecurityNumber = createdRental.SocialSecurityNumber,
            Category = createdRental.Category,
            PickupDate = createdRental.PickupDate,
            PickupMeterReading = createdRental.PickupMeterReading,
            RegistrationNumber = createdRental.RegistrationNumber
        };
    }

    public async Task<RentalDto> RegisterReturnAsync(string bookingNumber, CarReturnRegisterRequest request)
    {
        if(!Guid.TryParse(bookingNumber, out var bookingGuid))
        {
            throw new ArgumentException("Invalid booking number format", nameof(bookingNumber));
        }

        var rental = await _rentalRepository.GetRentalByBookingNumberAsync(bookingGuid) ?? throw new KeyNotFoundException("Rental not found for the provided booking number");

        if(rental.ReturnDate != null)
        {
            throw new InvalidOperationException("Return has already been registered for this rental");
        }

        if(request.ReturnDate < rental.PickupDate)
        {
            throw new ArgumentException("Return date cannot be earlier than pickup date", nameof(request.ReturnDate));
        }

        if(request.ReturnMeterReading < rental.PickupMeterReading)
        {
            throw new ArgumentException("Return meter reading cannot be less than pickup meter reading", nameof(request.ReturnMeterReading));
        }

        rental.ReturnDate = request.ReturnDate;
        rental.ReturnMeterReading = request.ReturnMeterReading;

        rental.TotalPrice = CalculateTotalPrice(rental);

        await _rentalRepository.UpdateAsync(rental);

        return new RentalDto
        {
            BookingNumber = rental.BookingNumber,
            RegistrationNumber = rental.RegistrationNumber,
            SocialSecurityNumber = rental.SocialSecurityNumber,
            Category = rental.Category,
            PickupDate = rental.PickupDate,
            PickupMeterReading = rental.PickupMeterReading,
            ReturnDate = rental.ReturnDate,
            ReturnMeterReading = rental.ReturnMeterReading,
            TotalPrice = rental.TotalPrice
        };
    }

    public decimal CalculateTotalPrice(Rental rental)
    {
        var rentalDto = new RentalDto
        {
            PickupDate = rental.PickupDate,
            ReturnDate = rental.ReturnDate,
            PickupMeterReading = rental.PickupMeterReading,
            ReturnMeterReading = rental.ReturnMeterReading,
            Category = rental.Category,
            RegistrationNumber = rental.RegistrationNumber,
            SocialSecurityNumber = rental.SocialSecurityNumber
        };

        var calculator = _priceCalculatorSelector.GetPriceCalculator(rental.Category);
        return calculator.CalculatePrice(rentalDto);
    }
}