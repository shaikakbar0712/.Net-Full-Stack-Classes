namespace HttpResponseHandler.Exceptions
{
    public class UnprocessableContentException : ClientErrorException
    {
        public UnprocessableContentException(string requestUrl)
            : base(422, "Unprocessable Content", requestUrl,
                "The request format is valid, but the field values are invalid.")
        {
        }
    }
}