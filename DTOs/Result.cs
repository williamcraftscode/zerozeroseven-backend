using System.Text.Json.Serialization;

namespace Backend.DTOs
{
    /// <summary>
    /// Standard API response
    /// </summary>
    /// <typeparam name="T">Type of data being returned</typeparam>
    public class Result<T>
    {
        [JsonPropertyName("success")]
        public bool IsSuccess { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; }

        [JsonPropertyName("data")]
        public T? Data { get; set; }

        [JsonPropertyName("errors")]
        public List<string> Errors { get; set; }

        [JsonPropertyName("timestamp")]
        public DateTime Timestamp { get; set; }
 
        public Result(bool isSuccess, string message, T? data = default, List<string>? errors = null)
        {
            IsSuccess = isSuccess;
            Message = message;
            Data = data;
            Errors = errors ?? new List<string>();
            Timestamp = DateTime.UtcNow;
        }

        public static Result<T> Success(string message)
        {
            return new Result<T>(true, message);
        }

        public static Result<T> Success(T data, string message = "Operation completed successfully")
        {
            return new Result<T>(true, message, data);
        }

        public static Result<T> Error(string message, List<string>? errors = null)
        {
            return new Result<T>(false, message, default(T), errors ?? new List<string> { message });
        }
    }

    /// <summary>
    /// Standard simple API response for success/error messages with no data
    /// </summary>
    public class Result
    {
        [JsonPropertyName("success")]
        public bool IsSuccess { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; }

        [JsonPropertyName("errors")]
        public List<string> Errors { get; set; }

        [JsonPropertyName("timestamp")]
        public DateTime Timestamp { get; set; }

        public Result(bool isSuccess, string message, List<string>? errors = null)
        {
            IsSuccess = isSuccess;
            Message = message;
            Errors = errors ?? new List<string>();
            Timestamp = DateTime.UtcNow;
        }

        public static Result Success(string message = "Operation completed successfully")
        {
            return new Result(true, message);
        }

        public static Result Error(string message, List<string>? errors = null)
        {
            return new Result(false, message, errors ?? new List<string> { message });
        }
    }
}