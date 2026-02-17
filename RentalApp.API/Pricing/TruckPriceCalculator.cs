using Microsoft.Extensions.Options;
using RentalApp.API.Models;

namespace RentalApp.API.Pricing;

public class TruckPriceCalculator : IPriceCalculator
{
    private readonly PriceConfig _priceConfig;

    public TruckPriceCalculator(IOptions<PriceConfig> priceConfig)
    {
        _priceConfig = priceConfig.Value;
    }

    public CarCategory Category => CarCategory.Truck;

    public decimal CalculatePrice(RentalDto rental)
    {
        return _priceConfig.BaseDayRental * rental.TotalDays() * 1.5m + _priceConfig.BaseKmPrice * rental.TotalKm() * 1.5m;
    }
}
