using RentalApp.API.Models;

namespace RentalApp.API.Pricing;

public class PriceCalculatorSelector
{
    private readonly Dictionary<CarCategory, IPriceCalculator>  _calculators;

    public PriceCalculatorSelector(IEnumerable<IPriceCalculator> calculators)
    {
        _calculators = calculators.ToDictionary(c => c.Category);
    }

    public IPriceCalculator GetPriceCalculator(CarCategory category)
    {
        if (_calculators.TryGetValue(category, out var calculator))
        {
            return calculator;
        }
        throw new NotSupportedException($"No price calculator found for category {category}");
    }
}