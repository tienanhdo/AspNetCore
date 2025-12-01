using Core.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Core.Attributes
{
    public class ValidateRequestAttribute : ActionFilterAttribute
    {
        // validate các thông tin về lỗi xảy ra trong quá trình binding và validation dữ liệu
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                // gom error thành List<string>, dạng: "field: message"
                var errors = context.ModelState
                    .Where(v => v.Value.Errors.Count > 0)
                    .SelectMany(kvp =>
                    {
                        var key = kvp.Key;
                        // hạ lowercase ký tự đầu cho giống convention cũ
                        if (!string.IsNullOrEmpty(key))
                        {
                            key = $"{char.ToLower(key[0])}{key.Substring(1)}";
                        }

                        return kvp.Value.Errors.Select(e => $"{key}: {e.ErrorMessage}");
                    })
                    .ToList();

                var result = ApiResult<object>.Unprocessable(
                    message: "Dữ liệu không hợp lệ",
                    errors: errors
                );

                context.HttpContext.Response.StatusCode = result.StatusCode;
                context.Result = new ObjectResult(result)
                {
                    StatusCode = result.StatusCode
                };

                return;
            }
        }
    }
}
