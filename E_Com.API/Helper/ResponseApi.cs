namespace E_Com.API.Helper
{
    public class ResponseApi
    {
        public int statusCode { get; set; }
        public string? message { get; set; }

        private string? GetResponseMeaasge(int StatusCode)
        {
            return statusCode switch
            {
                200 => "Done",
                400 => "BadRequest",
                401 => "Un authorized",
                500 => "Server Error",
                _ => null,
            };
        }
        public ResponseApi(int statusCode,string? Message= null)
        {
            this.statusCode = statusCode;
            this.message = Message?? GetResponseMeaasge(statusCode);
        }
    }
}
