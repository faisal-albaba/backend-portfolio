namespace OnMyWay.Service.Exceptions;

public class BusinessRuleException : AppException
{
    public BusinessRuleException(string message) : base(message)
    {
    }
}
