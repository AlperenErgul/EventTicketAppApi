namespace Application.Exceptions
{
    public class AlreadyExistsException : BaseException
    {
        public AlreadyExistsException(string message) : base(message, 409)
        {
        }
        
    }
}