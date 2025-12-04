namespace week6;

public class MathOps
{
    public int Add(int a, int b) => a + b;
    public int Subtract(int a, int b) => a - b;
}

public class Discounts
{
    public double FestivalDiscount(double price) => price * 0.80;
    public double SeasonalDiscount(double price) => price * 0.90;
    public double NoDiscount(double price) => price;
}
