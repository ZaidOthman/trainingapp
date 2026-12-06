namespace TrainingApp.Common;

/// <summary>
/// Thrown by the service layer when a business rule is broken
/// (for example: duplicate username). Controllers catch it and show the message to the user.
/// </summary>
public class BusinessRuleException : Exception
{
    public BusinessRuleException(string message) : base(message)
    {
    }
}
