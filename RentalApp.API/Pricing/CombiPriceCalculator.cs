using Microsoft.Extensions.Options;
using RentalApp.API.Models;

namespace RentalApp.API.Pricing;


public class CombiPriceCalculator: IPriceCalculator
{
    private readonly PriceConfig _priceConfig;

    public CombiPriceCalculator(IOptions<PriceConfig> priceConfig)
    {
        _priceConfig = priceConfig.Value;
    }

    public CarCategory Category => CarCategory.Combi;

    public decimal CalculatePrice(RentalDto rental)
    {
        return _priceConfig.BaseDayRental * rental.TotalDays() * 1.3m + _priceConfig.BaseKmPrice * rental.TotalKm();
    }
}