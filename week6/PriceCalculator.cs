namespace week6;

public class PriceCalculator
{
    public double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
        => strategy(originalPrice);
}
