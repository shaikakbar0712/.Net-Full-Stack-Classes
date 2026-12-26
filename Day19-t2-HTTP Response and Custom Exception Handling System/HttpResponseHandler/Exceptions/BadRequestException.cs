namespace HttpResponseHandler.Exceptions
{
    public class BadRequestException : ClientErrorException
    {
        public BadRequestException(string requestUrl)
            : base(400, "Bad Request", requestUrl,
                "The request contains invalid data.")
        {
        }
    }
}