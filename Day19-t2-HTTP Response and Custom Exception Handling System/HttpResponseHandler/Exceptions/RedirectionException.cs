namespace HttpResponseHandler.Exceptions
{
    public class RedirectionException : HttpResponseException
    {
        public string RedirectUrl { get; }
        public string HttpMethod { get; }

        public RedirectionException(
            int statusCode,
            string statusName,
            string requestUrl,
            string redirectUrl,
            string message,
            string httpMethod = "GET"
        ) : base(statusCode, statusName, requestUrl, message)
        {
            RedirectUrl = redirectUrl;
            HttpMethod = httpMethod;
        }
    }
}