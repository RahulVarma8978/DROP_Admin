namespace CPPA.SharedKernel.DTOs.Zendesk
{
    public class ApiResult
    {
        /// <summary>
        /// Indicates if the request was successful.
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Optional human-readable message (success/failure reason).
        /// </summary>
        public string? Message { get; set; }

        /// <summary>
        /// Error details (stack trace, validation issues, etc).
        /// </summary>
        public string? Error { get; set; }

        /// <summary>
        /// Creates a success result.
        /// </summary>
        public static ApiResult Ok(string? message = null) =>
            new ApiResult { Success = true, Message = message };

        /// <summary>
        /// Creates a failed result with message/error.
        /// </summary>
        public static ApiResult Fail(string message, string? error = null) =>
            new ApiResult { Success = false, Message = message, Error = error };
    }
    /// <summary>
    /// Generic API result with data payload.
    /// </summary>
    /// <typeparam name="T">Type of data returned</typeparam>
    public class ApiResult<T> : ApiResult
    {
        /// <summary>
        /// The data payload returned from the API.
        /// </summary>
        public T? Data { get; set; }

        /// <summary>
        /// Creates a success result with data.
        /// </summary>
        public static ApiResult<T> Ok(T data, string? message = null) =>
            new ApiResult<T> { Success = true, Data = data, Message = message };

        /// <summary>
        /// Creates a failed result with message/error.
        /// </summary>
        public static new ApiResult<T> Fail(string message, string? error = null) =>
            new ApiResult<T> { Success = false, Message = message, Error = error };
    }

}
