namespace TourAgency.BLL.Exceptions
{
    public class ValidationException : BusinessException
    {
        public ValidationException(string message) : base(message)
        {
        }
    }
}