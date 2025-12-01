namespace Core.Extensions
{
    public static class ExceptionExtensions
    {
        public static string BuildFullErrorMessage(this Exception ex)
        {
            var message = ex.Message + "\r\n" + ex.StackTrace;

            var inner = ex.InnerException;
            while (inner != null)
            {
                message += "\r\n--------------------------------------------------\r\n";
                message += inner.Message + "\r\n" + inner.StackTrace;
                inner = inner.InnerException;
            }

            return message;
        }
    }
}
