namespace Auth.API.Utilities
{
    public class ApiResponse<T>
    {
        public bool Status { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Output { get; set; }

        public static ApiResponse<T> Success(T? output, string message = "Success")
        {
            return new ApiResponse<T>
            {
                Status = true,
                Message = message,
                Output = output
            };
        }

        public static ApiResponse<T> Fail(string message)
        {
            return new ApiResponse<T>
            {
                Status = false,
                Message = message,
                Output = default
            };
        }
    }
}
