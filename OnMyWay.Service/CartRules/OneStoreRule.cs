using OnMyWay.Service.Dtos;
using OnMyWay.Service.Exceptions;

namespace OnMyWay.Service.CartRules;

public class OneStoreRule : ICartLineRule
{
    public void Check(NewCartLineDto newLine)
    {
        if (newLine.CartStoreId.HasValue && newLine.CartStoreId != newLine.StoreId)
        {
            throw new ConflictException($"Your cart holds products of another store. Empty your cart to order from {newLine.StoreName}.");
        }
    }
}
