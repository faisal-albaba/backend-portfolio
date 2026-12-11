using System.Linq;
using OnMyWay.Service.Dtos;
using OnMyWay.Service.Exceptions;

namespace OnMyWay.Service.CartRules;

public class OptionsOfProductRule : ICartLineRule
{
    public void Check(NewCartLineDto newLine)
    {
        var chosenIds = newLine.ChosenOptionIds;

        if (chosenIds.Count != chosenIds.Distinct().Count())
        {
            throw new BusinessRuleException("Choose each option only once.");
        }

        var allOptionIds = newLine.OptionGroups
            .SelectMany(g => g.Options)
            .Select(o => o.Id)
            .ToHashSet();

        foreach (var optionId in chosenIds)
        {
            if (!allOptionIds.Contains(optionId))
            {
                throw new BusinessRuleException($"Option {optionId} is not an option of {newLine.ProductName}.");
            }
        }
    }
}
