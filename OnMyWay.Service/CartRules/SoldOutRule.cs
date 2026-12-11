using OnMyWay.Service.Dtos;
using OnMyWay.Service.Exceptions;

namespace OnMyWay.Service.CartRules;

public class SoldOutRule : ICartLineRule
{
    public void Check(NewCartLineDto newLine)
    {
        if (newLine.IsSoldOut || newLine.StockQuantity == 0)
        {
            throw new BusinessRuleException($"{newLine.ProductName} is sold out.");
        }
    }
}
