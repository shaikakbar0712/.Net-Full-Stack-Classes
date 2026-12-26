namespace HttpResponseHandler.Exceptions
{
    public class RequestTimeoutException : ClientErrorException
    {
        public RequestTimeoutException(string requestUrl)
            : base(408, "Request Timeout", requestUrl,
                "The request was not received within the allowed time.")
        {
        }
    }
}