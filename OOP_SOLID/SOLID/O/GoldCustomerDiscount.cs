namespace OOP_SOLID.SOLID;

public class GoldCustomerDiscount : IDiscountStrategy    
{
    public double CalculateDiscount(double amount)
    {
        return amount * 0.2;
    }
}