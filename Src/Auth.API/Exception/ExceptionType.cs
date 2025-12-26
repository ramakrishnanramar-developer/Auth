namespace Auth.API
{
    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message) { }
    }
    public class AuthException : Exception
    {
        public int StatusCode { get; }

        public AuthException(string message, int statusCode = 401)
            : base(message)
        {
            StatusCode = statusCode;
        }
    }
}
