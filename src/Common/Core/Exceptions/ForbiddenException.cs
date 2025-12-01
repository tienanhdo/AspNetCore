namespace Core.Exceptions
{
    public class ForbiddenException : UnauthorizedAccessException
    {
        public ForbiddenException() : base("Bạn không có quyền truy cập.")
        {
        }

        public ForbiddenException(string message) : base(message)
        {
        }

        public ForbiddenException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
