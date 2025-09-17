namespace OOP_SOLID.SOLID;

// public class DiscountCalculator
// {
//     public Double CalculateDiscount(string custumerType, Double amount)
//     {
//         switch (custumerType)
//         {
//             case "Regular": return amount * 0.1;
//             case "Gold": return amount * 0.2;
//             case "Silver": return amount * 0.15;
//         }
//         return amount;
//     }
// }

public class DiscountCalculator(IDiscountStrategy discountStrategy)
{
    public Double CalculateDiscount(Double amount)
    {
        return discountStrategy.CalculateDiscount(amount);
    }
}
