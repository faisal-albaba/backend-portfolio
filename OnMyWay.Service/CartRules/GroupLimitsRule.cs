using System.Linq;
using OnMyWay.Service.Dtos;
using OnMyWay.Service.Exceptions;

namespace OnMyWay.Service.CartRules;

public class GroupLimitsRule : ICartLineRule
{
    public void Check(NewCartLineDto newLine)
    {
        foreach (var group in newLine.OptionGroups)
        {
            var chosenInGroup = newLine.ChosenOptionIds
                .Count(id => group.Options.Any(o => o.Id == id));

            if (group.MinOptions == group.MaxOptions)
            {
                if (chosenInGroup != group.MinOptions)
                {
                    throw new BusinessRuleException($"Choose exactly {group.MinOptions} of {group.Name}.");
                }
            }
            else
            {
                if (chosenInGroup > group.MaxOptions)
                {
                    throw new BusinessRuleException($"Choose up to {group.MaxOptions} of {group.Name}.");
                }
                if (chosenInGroup < group.MinOptions)
                {
                    throw new BusinessRuleException($"Choose from {group.MinOptions} to {group.MaxOptions} of {group.Name}.");
                }
            }
        }
    }
}
