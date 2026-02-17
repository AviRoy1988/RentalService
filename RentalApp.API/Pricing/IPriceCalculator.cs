using RentalApp.API.Models;

namespace RentalApp.API.Pricing;

public interface IPriceCalculator
{
    decimal CalculatePrice(RentalDto rental);
    CarCategory Category { get; }
}
