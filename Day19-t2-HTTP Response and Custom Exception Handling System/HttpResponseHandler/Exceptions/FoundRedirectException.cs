namespace HttpResponseHandler.Exceptions
{
    public class FoundRedirectException : RedirectionException
    {
        public FoundRedirectException(
            string requestUrl,
            string redirectUrl
        ) : base(
            302,
            "Found",
            requestUrl,
            redirectUrl,
            "Resource is temporarily available at a different location."
        )
        {
        }
    }
}