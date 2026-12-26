namespace HttpResponseHandler.Exceptions
{
    public class PermanentRedirectException : RedirectionException
    {
        public PermanentRedirectException(
            string requestUrl,
            string redirectUrl,
            string httpMethod = "POST"
        ) : base(
            308,
            "Permanent Redirect",
            requestUrl,
            redirectUrl,
            "Resource is permanently redirected. HTTP method is preserved.",
            httpMethod
        )
        {
        }
    }
}