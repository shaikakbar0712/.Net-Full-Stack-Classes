namespace HttpResponseHandler.Exceptions
{
    public class ServiceUnavailableException : ServerErrorException
    {
        public ServiceUnavailableException(string requestUrl)
            : base(503, "Service Unavailable", requestUrl,
                "Server is temporarily unavailable.")
        {
        }
    }
}