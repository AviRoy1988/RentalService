using Microsoft.EntityFrameworkCore;
using RentalApp.API.Data;
using RentalApp.API.Models;


namespace RentalApp.API.Repositories;


public class RentalRepository: Repository<Rental>, IRentalRepository
{
    private readonly RentalDBContext _context;

    public RentalRepository(RentalDBContext context) : base(context)
    {
        _context = context;
    }

    public async Task<Rental?> GetRentalByBookingNumberAsync(Guid bookingNumber)
    {
        return await _context.Rentals.FirstOrDefaultAsync(r => r.BookingNumber == bookingNumber);
    }
}