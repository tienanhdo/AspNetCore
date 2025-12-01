using Core.Models.Base;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.AggregatesModel.Master.Identity
{
    /// <summary>
    ///  Bảng này chứa thông tin về vai trò của người dùng trong hệ thống, bao gồm khóa ngoại đến bảng AspNetUsers và bảng AspNetRoles.
    /// </summary>
    public class ApplicationUserRole : IdentityUserRole<Guid> , IAuditableEntity
    {
        public virtual ApplicationUser User { get; set; }
        public virtual ApplicationRole Role { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
    }
}
