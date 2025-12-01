using Core.Models.PageQuery;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System.Runtime.Serialization;

namespace Core.Models
{
    // Kết quả trả về từ API
    public class ApiResult<T>
    {
        public bool Success { get; set; }        // true: thành công, false: lỗi
        public string Message { get; set; }      // Thông điệp chung
        public int StatusCode { get; set; }      // HTTP Status code (200, 400, 404, 500, ...)
        [DataMember] public T Data { get; set; }  // Dữ liệu trả về (nếu có)
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)] public PagingSP Paging { get; set; }  // Thông tin phân trang (nếu có)
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)] public List<string>? Errors { get; set; }  // Danh sách lỗi dạng string
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)] public string StackTrace { get; set; }   // Full stacktrace / developer message (DEV dùng, Prod có thể ẩn)

        #region Constructors thành công

        // Mặc định: thành công, không data
        public ApiResult()
        {
            StatusCode = StatusCodes.Status200OK;
            Success = true;
        }

        // Thành công: có data
        public ApiResult(T data)
        {
            Data = data;
            StatusCode = StatusCodes.Status200OK;
            Success = true;
        }

        // Thành công: có data + message
        public ApiResult(T data, string message)
        {
            Data = data;
            Message = message;
            StatusCode = StatusCodes.Status200OK;
            Success = true;
        }

        // Thành công: có data + paging
        public ApiResult(T data, PagingSP paging)
        {
            Data = data;
            Paging = paging;
            StatusCode = StatusCodes.Status200OK;
            Success = true;
        }

        // Thành công: có data + message + paging
        public ApiResult(T data, string message, PagingSP paging)
        {
            Data = data;
            Message = message;
            Paging = paging;
            StatusCode = StatusCodes.Status200OK;
            Success = true;
        }

        #endregion

        #region Constructors lỗi

        // Lỗi: status + message (+ optional errors + stackTrace)
        public ApiResult(int statusCode, string message, List<string> errors = null, string stackTrace = null)
        {
            StatusCode = statusCode;
            Message = message;
            Success = false;
            Errors = errors;
            StackTrace = stackTrace;
        }

        #endregion

        #region Static helpers (dùng cho gọn ở Controller)

        // 200 OK
        public static ApiResult<T> Ok(T data, string message = null, PagingSP paging = null)
        {
            return new ApiResult<T>(data, message, paging);
        }

        // 400 Bad Request
        public static ApiResult<T> BadRequest(string message, IEnumerable<string> errors = null, string stackTrace = null)
        {
            return new ApiResult<T>(
                StatusCodes.Status400BadRequest,
                message,
                errors?.ToList(),
                stackTrace
            );
        }

        // 404 Not Found
        public static ApiResult<T> NotFound(string message, IEnumerable<string> errors = null, string stackTrace = null)
        {
            return new ApiResult<T>(
                StatusCodes.Status404NotFound,
                message,
                errors?.ToList(),
                stackTrace
            );
        }

        // 422 Unprocessable Entity (validate lỗi)
        public static ApiResult<T> Unprocessable(string message, IEnumerable<string> errors = null, string stackTrace = null)
        {
            return new ApiResult<T>(
                StatusCodes.Status422UnprocessableEntity,
                message,
                errors?.ToList(),
                stackTrace
            );
        }

        // 500 Internal Server Error
        public static ApiResult<T> ServerError(string message, IEnumerable<string> errors = null, string stackTrace = null)
        {
            return new ApiResult<T>(
                StatusCodes.Status500InternalServerError,
                message,
                errors?.ToList(),
                stackTrace
            );
        }

        #endregion
    }
}
