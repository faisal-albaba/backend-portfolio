using OnMyWay.Service.Dtos;
using OnMyWay.Service.Exceptions;

namespace OnMyWay.Service.CartRules;

public class PausedStoreRule : ICartLineRule
{
    public void Check(NewCartLineDto newLine)
    {
        if (newLine.StoreIsPaused)
        {
            throw new BusinessRuleException($"{newLine.StoreName} has paused its orders.");
        }
    }
}
