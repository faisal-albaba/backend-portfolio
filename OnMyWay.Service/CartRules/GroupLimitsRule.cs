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

            if (group.MinQty == group.MaxQty)
            {
                if (chosenInGroup != group.MinQty)
                {
                    throw new BusinessRuleException($"Choose exactly {group.MinQty} of {group.Name}.");
                }
            }
            else
            {
                if (chosenInGroup > group.MaxQty)
                {
                    throw new BusinessRuleException($"Choose up to {group.MaxQty} of {group.Name}.");
                }
                if (chosenInGroup < group.MinQty)
                {
                    throw new BusinessRuleException($"Choose from {group.MinQty} to {group.MaxQty} of {group.Name}.");
                }
            }
        }
    }
}
