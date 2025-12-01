using Core.Models.Base;
using Infrastructure.AggregatesModel.Master.SystemAdministration;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.AggregatesModel.Master.Identity
{
    /// <summary>
    /// Bảng này chứa các thông tin của người dùng đăng ký trong hệ thống, bao gồm
    /// tên đăng nhập, email, mật khẩu được băm, ngày tạo tài khoản, địa chỉ IP tạo tài khoản và các thông tin khác.
    /// </summary>
    public class ApplicationUser : IdentityUser<Guid> , IAuditableEntity
    {
        /// <summary>
        /// Tên đầy đủ
        /// </summary>
        public string FullName { get; set; }
        /// <summary>
        /// quản trị viên cấp cao
        /// </summary>
        public bool IsSuperAdmin { get; set; }
        /// <summary>
        /// quản trị viên
        /// </summary>
        public bool IsAdmin { get; set; }
        /// <summary>
        /// Môt tả 
        /// </summary>
        public string? Description { get; set; }
        /// <summary>
        /// Đăng nhập lần đầu tiên
        /// </summary>
        public bool IsFirstLogin { get; set; }
        /// <summary>
        /// Ngày sinh
        /// </summary>
        public DateTime? Birthdate { get; set; }
        /// <summary>
        /// Avatar
        /// </summary>
        public string? Avatar { get; set; }
        /// <summary>
        /// Tổ đội
        /// </summary>
        public Guid? TeamId { get; set; }
        /// <summary>
        /// Chức danh
        /// </summary>
        public Guid? PositionId { get; set; }
        public Team? Team { get; set; }
        public Position? Position { get; set; }
        public virtual ICollection<ApplicationUserRole> UserRoles { get; set; }
        public virtual ICollection<ApplicationUserToken> UserTokens { get; set; }


        public bool IsDeleted { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
    }
}
