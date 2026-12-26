namespace HttpResponseHandler.Exceptions
{
    public class ConflictException : ClientErrorException
    {
        public ConflictException(string requestUrl)
            : base(409, "Conflict", requestUrl,
                "The requested resource already exists.")
        {
        }
    }
}