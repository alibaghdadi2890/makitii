namespace Makitii.Domain.Common
{
    public class BusinessRuleException : Exception
    {
        public BusinessRuleException(string message)
            : base(message)
        {
        }

        public BusinessRuleException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        public BusinessRuleException(string rule, string message)
            : base(message)
        {
            Rule = rule;
        }

        public string? Rule { get; }
    }
}