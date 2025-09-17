namespace OOP_SOLID.SOLID;

public class SilverCustomerDiscount : IDiscountStrategy
{
    public double CalculateDiscount(double amount)
    {
        return amount * 0.15;
    }
}