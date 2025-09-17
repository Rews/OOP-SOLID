namespace OOP_SOLID.SOLID;

public class RegularCustomerDiscount : IDiscountStrategy    
{
    public double CalculateDiscount(double amount)
    {
       return amount * 0.1;
    }
}