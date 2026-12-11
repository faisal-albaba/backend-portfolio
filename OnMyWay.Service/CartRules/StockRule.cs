using OnMyWay.Service.Dtos;
using OnMyWay.Service.Exceptions;

namespace OnMyWay.Service.CartRules;

public class StockRule : ICartLineRule
{
    public void Check(NewCartLineDto newLine)
    {
        if (newLine.Quantity > newLine.StockQuantity)
        {
            throw new BusinessRuleException($"Only {newLine.StockQuantity} {newLine.ProductName} left.");
        }
    }
}
