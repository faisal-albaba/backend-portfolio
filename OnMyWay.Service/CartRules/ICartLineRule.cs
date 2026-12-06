using OnMyWay.Service.Dtos;

namespace OnMyWay.Service.CartRules;

public interface ICartLineRule
{
    void Check(NewCartLineDto newLine);
}
