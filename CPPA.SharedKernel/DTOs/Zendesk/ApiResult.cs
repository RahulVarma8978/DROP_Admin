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

}
