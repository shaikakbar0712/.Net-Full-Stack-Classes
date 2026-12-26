namespace HttpResponseHandler.Exceptions
{
    public class NotFoundException : ClientErrorException
    {
        public NotFoundException(string requestUrl)
            : base(404, "Not Found", requestUrl,
                "The requested resource does not exist.")
        {
        }
    }
}