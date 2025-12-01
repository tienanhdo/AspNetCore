using Core.Models.Base;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.AggregatesModel.Master.Identity
{
    /// <summary>
    /// Bảng này chứa thông tin về việc đăng nhập của người dùng thông qua mạng xã hội, bao gồm khóa ngoại đến bảng AspNetUsers, tên đăng nhập mạng xã hội và ID khóa.
    /// </summary>
    public class ApplicationUserLogin : IdentityUserLogin<Guid>, IAuditableEntity
    {
        public bool IsDeleted { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
    }
}
