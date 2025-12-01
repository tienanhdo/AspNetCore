using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.RateLimiting;

namespace Infrastructure.Configurations
{
    public static class RateLimiterConfig
    {
        public static void AddRatelimit(this IServiceCollection services)
        {
            // Đăng ký dịch vụ RateLimiter và cấu hình các chính sách
            services.AddRateLimiter(options =>
            {
                //// Chính sách Fixed Window (cửa sổ cố định)
                //options.AddFixedWindowLimiter(policyName: "fixed", opt =>
                //{
                //    opt.PermitLimit = 5; // cho phép 5 request trong mỗi cửa sổ
                //    opt.Window = TimeSpan.FromSeconds(10); // cửa sổ 10 giây
                //    opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                //    opt.QueueLimit = 2; // giới hạn thêm 2 request trong queue
                //});
            
                //// Chính sách Sliding Window (cửa sổ trượt)
                //options.AddSlidingWindowLimiter(policyName: "sliding", opt =>
                //{
                //    opt.PermitLimit = 5; // cho phép 5 request trong mỗi cửa sổ
                //    opt.Window = TimeSpan.FromSeconds(10); // cửa sổ 10 giây
                //    opt.SegmentsPerWindow = 5; // chia cửa sổ thành 5 đoạn
                //    opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                //    opt.QueueLimit = 2;
                //});

                // Sử dụng partitioner để thực hiện limit theo mỗi IP
                options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
                {
                    // Sử dụng địa chỉ IP của client làm key cho rate limiting.
                    var ipAddress = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                    return RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey: ipAddress,
                        factory: partition =>
                            new FixedWindowRateLimiterOptions
                            {
                                PermitLimit = 100,
                                Window = TimeSpan.FromSeconds(10),
                                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                                QueueLimit = 0 // hoặc số lượng yêu cầu chờ mà bạn muốn cho phép
                            });
                });
            });
        }
    }
}
