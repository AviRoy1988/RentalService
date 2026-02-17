using RentalApp.API.Models;
using RentalApp.API.Models.DTO;


namespace RentalApp.API.Services;
public interface IRentalService
{
    Task<RentalDto> RegisterPickupAsync(CarPickupRegisterRequest request);
    Task<RentalDto> RegisterReturnAsync(string bookingNumber, CarReturnRegisterRequest request);
    Task<RentalDto?> GetRentalByBookingNumberAsync(string bookingNumber);
    Task<IEnumerable<RentalDto>> GetAllRentalsAsync();
    Task DeleteRentalAsync(Guid bookingNumber);
}