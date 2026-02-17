using RentalApp.API.Models;

namespace RentalApp.API.Repositories;

public interface IRentalRepository : IRepository<Rental>
{
    Task<Rental?> GetRentalByBookingNumberAsync(Guid bookingNumber);
}