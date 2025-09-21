namespace Makitii.Domain.Common
{
    public class ConflictException : Exception
    {
        public ConflictException(string message)
            : base(message)
        {
        }

        public ConflictException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        public ConflictException(string resource, string identifier)
            : base($"A conflict occurred with {resource} '{identifier}'. The resource already exists or is in use.")
        {
            Resource = resource;
            Identifier = identifier;
        }

        public string? Resource { get; }
        public string? Identifier { get; }
    }
}