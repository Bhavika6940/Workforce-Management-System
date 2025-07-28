namespace JobPortal.API.Common
{
    public class ApiResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;

        public static ApiResponse Ok(string message) => new ApiResponse { Success = true, Message = message };
        public static ApiResponse Fail(string message) => new ApiResponse { Success = false, Message = message };

    }

    public class ApiResponse<T> : ApiResponse
    {
        public T Data { get; set; }

        public static ApiResponse<T> SuccessResponse(T data, string message = "")
        {
            return new ApiResponse<T> { Success = true, Message = message, Data = data };
        }

        public static ApiResponse<T> FailResponse(string message = "")
        {
            return new ApiResponse<T> { Success = false, Message = message };
        }
    }
}
