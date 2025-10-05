namespace ByWay.APIs.ErrorHandling
{
    public class ApiResponse
    {
        public int statusCode { get; set; }
        public string? message { get; set; }

        public ApiResponse(int StatusCode, string? Message = null)
        {
            statusCode = StatusCode;
            message = Message ?? GetMessage();
        }

        private string? GetMessage()
        {
            return statusCode switch
            {
                400 => "Bad Request: The server could not understand the request due to invalid syntax.",
                401 => "Unauthorized: You must authenticate before accessing this resource.",
                404 => "Not Found: The requested resource could not be found on the server.",
                500 => "Internal Server Error: An unexpected error occurred. Please try again later.",
                _ => null
            };
        }
    }
}
