namespace HttpResponseHandler.Exceptions
{
    public class TemporaryRedirectException : RedirectionException
    {
        public TemporaryRedirectException(
            string requestUrl,
            string redirectUrl,
            string httpMethod = "POST"
        ) : base(
            307,
            "Temporary Redirect",
            requestUrl,
            redirectUrl,
            "Resource is temporarily redirected. HTTP method is preserved.",
            httpMethod
        )
        {
        }
    }
}