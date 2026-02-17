using Microsoft.Extensions.Options;
using RentalApp.API.Models;

namespace RentalApp.API.Pricing;

public class SmallCarPricingCalculator : IPriceCalculator
{
    public readonly PriceConfig _priceConfig;
    public SmallCarPricingCalculator( IOptions<PriceConfig> priceConfig)
    {
        _priceConfig = priceConfig.Value;
    }
    public CarCategory Category => CarCategory.SmallCar;

    public decimal CalculatePrice(RentalDto rental)
    {
        var basePrice = _priceConfig.BaseDayRental; 
        return basePrice * rental.TotalDays();
    }
}